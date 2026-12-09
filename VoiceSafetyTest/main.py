import warnings
warnings.filterwarnings("ignore")

from speechbrain.inference.speaker import SpeakerRecognition

print("Ładowanie modelu ECAPA-TDNN")
# VoxCeleb
verification = SpeakerRecognition.from_hparams(
    source="speechbrain/spkrec-ecapa-voxceleb",
    savedir="tmpdir_model"
)

print("\nRozpoczęcie testów podobieństwa mowy")

# TEST 1: Comparing orgininal sample with another original sample
score_orig, prediction_orig = verification.verify_files("surowy1.mp3", "surowy2.mp3")
print(f"1. Oryginał i Oryginał  Podobieństwo: {score_orig.item():.4f} | Czy to ta sama osoba?: {prediction_orig.item()}")

# TEST 2: Comparing original sample with masked sample
# Pitch = 0.75
score_mask, prediction_mask = verification.verify_files("surowy1.mp3", "zamaskowanypitch075.mp3")
print(f"2. Oryginał i Zamaskowany pitch = 0.75  Podobieństwo: {score_mask.item():.4f} | Czy to ta sama osoba?: {prediction_mask.item()}")

# TEST 3: Comparing original sample with masked sample
# Pitch = 1.0
score_mask, prediction_mask = verification.verify_files("surowy1.mp3", "zamaskowanypitch100.mp3")
print(f"3. Oryginał i Zamaskowany pitch = 1.0 Podobieństwo: {score_mask.item():.4f} | Czy to ta sama osoba?: {prediction_mask.item()}")

# TEST 4: Comparing original sample with masked sample
# Pitch = 1.25
score_mask, prediction_mask = verification.verify_files("surowy1.mp3", "zamaskowanypitch125.mp3")
print(f"4. Oryginał i Zamaskowany pitch = 1.25 Podobieństwo: {score_mask.item():.4f} | Czy to ta sama osoba?: {prediction_mask.item()}")

# TEST 5: Comparing original sample with masked sample
# Pitch = 1.5
score_mask, prediction_mask = verification.verify_files("surowy1.mp3", "zamaskowanypitch150.mp3")
print(f"5. Oryginał i Zamaskowany pitch = 1.5 Podobieństwo: {score_mask.item():.4f} | Czy to ta sama osoba?: {prediction_mask.item()}")

# TEST 6: Comparing original sample with masked sample
# Pitch = 1.75
score_mask, prediction_mask = verification.verify_files("surowy1.mp3", "zamaskowanypitch175.mp3")
print(f"6. Oryginał i Zamaskowany pitch = 1.75 Podobieństwo: {score_mask.item():.4f} | Czy to ta sama osoba?: {prediction_mask.item()}")
