using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    /// <summary>
    /// Provides memory isolation and prevents artifacts
    /// </summary>
    public sealed class ZeroLatencyProvider : IWaveProvider
    {
        private const int MaxBufferSize = 65536;
        private const int BufferMask = MaxBufferSize - 1;

        private readonly byte[] circularBuffer = new byte[MaxBufferSize];

        private readonly byte[] inputCopyBuffer = new byte[MaxBufferSize];

        // Buffer for WaveWriter 
        private byte[] lastProcessedBuffer = Array.Empty<byte>();

        private int writePtr = 0;
        private int readPtr = 0;

        public WaveFormat WaveFormat { get; private set; }

        public ZeroLatencyProvider(WaveFormat format)
        {
            WaveFormat = format;
        }
        
        /// <summary>
        /// Writes data to output buffer
        /// </summary>
        /// <param name="buffer">Input buffer</param>
        /// <param name="count">Sample count</param>
        public void WriteAndProcess(byte[] buffer, int count)
        {
            Buffer.BlockCopy(buffer, 0, inputCopyBuffer, 0, count);
            byte[] processed = inputCopyBuffer;

            const int MaxQueueBytes = 6144;

            int writePos = Volatile.Read(ref writePtr);
            int readPos = Volatile.Read(ref readPtr);
            int currentBuffered = (writePos - readPos + MaxBufferSize) & BufferMask;

            // On overflow
            if (currentBuffered > MaxQueueBytes)
            {
                int newReadPos = (writePos - (MaxQueueBytes / 2) + MaxBufferSize) & BufferMask;

                // Prevents from artifacts
                newReadPos &= ~3; // if stereo newReadPos &= ~3 / mono 1;

                Volatile.Write(ref readPtr, newReadPos);
            }

            for (int i = 0; i < count; i++)
            {
                circularBuffer[writePos] = processed[i];
                writePos = (writePos + 1) & BufferMask;
            }

            // new pointer for playback
            Volatile.Write(ref writePtr, writePos);

            if (lastProcessedBuffer.Length < count) lastProcessedBuffer = new byte[count];
            Buffer.BlockCopy(processed, 0, lastProcessedBuffer, 0, count);
        }


        int IWaveProvider.Read(byte[] buffer, int offset, int count)
        {
            int availableBytes = (writePtr - readPtr + MaxBufferSize) & BufferMask;
            int bytesToRead = Math.Min(availableBytes, count);

            for (int i = 0; i < bytesToRead; i++)
            {
                buffer[offset + i] = circularBuffer[readPtr];
                readPtr = (readPtr + 1) & BufferMask;
            }

            if (bytesToRead < count)
            {
                Array.Clear(buffer, offset + bytesToRead, count - bytesToRead);
            }

            return count;
        }

        /// <summary>
        /// Returns last processed buffer
        /// </summary>
        /// <returns>Buffer</returns>
        //public byte[] GetLastProcessedBuffer() => lastProcessedBuffer;
    }
}
