using UnityEngine;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CloudBasedPetShelter.Core;
using CloudBasedPetShelter.Models;

#if USE_FIREBASE
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Storage;
#endif

namespace CloudBasedPetShelter.Managers
{
    public class FirebaseManager : MonoBehaviour, IService
    {
        [SerializeField] private bool _enableFirebase = true;
        [SerializeField] private string _petsCollection = "pets";
        [SerializeField] private string _adoptionsCollection = "adoptions";

        public bool IsInitialized { get; private set; }
        public bool IsFirebaseEnabled => _enableFirebase;

#if USE_FIREBASE
        private FirebaseApp _app;
        private FirebaseAuth _auth;
        private FirebaseDatabase _database;
        private FirebaseStorage _storage;
#endif

        public event Action OnFirebaseInitialized;
        public event Action<string> OnFirebaseError;

        public async Task InitializeAsync()
        {
            if (!_enableFirebase)
            {
                Log("Firebase is disabled.");
                IsInitialized = true;
                return;
            }

            try
            {
                Log("Initializing Firebase...");

#if USE_FIREBASE
                var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

                if (dependencyStatus == DependencyStatus.Available)
                {
                    _app = FirebaseApp.DefaultInstance;
                    _auth = FirebaseAuth.DefaultInstance;
                    _database = FirebaseDatabase.DefaultInstance;
                    _storage = FirebaseStorage.DefaultInstance;

                    IsInitialized = true;
                    OnFirebaseInitialized?.Invoke();
                    Log("Firebase initialized successfully.");
                }
                else
                {
                    OnFirebaseError?.Invoke($"Firebase dependencies not available: {dependencyStatus}");
                    Debug.LogError($"[FirebaseManager] Could not resolve all Firebase dependencies: {dependencyStatus}");
                }
#else
                await Task.Delay(100);
                Log("Firebase SDK not imported. Running in simulation mode.");
                IsInitialized = true;
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Initialization error: {ex.Message}");
                throw;
            }
        }

        public void Shutdown()
        {
            Log("Firebase manager shutting down...");
        }

        public async Task SignInAnonymouslyAsync()
        {
            if (!IsInitialized || !_enableFirebase) return;

            try
            {
                Log("Signing in anonymously...");

#if USE_FIREBASE
                await _auth.SignInAnonymouslyAsync();
                Log($"Anonymous user signed in: {_auth.CurrentUser.UserId}");
#else
                await Task.Delay(100);
                Log("Firebase not available - simulated anonymous sign-in.");
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Sign-in error: {ex.Message}");
                throw;
            }
        }

        public async Task SyncPetToCloudAsync(Pet pet)
        {
            if (!IsInitialized || !_enableFirebase) return;

            try
            {
                Log($"Syncing pet {pet.Name} to cloud...");

#if USE_FIREBASE
                var petData = new Dictionary<string, object>
                {
                    ["id"] = pet.Id,
                    ["name"] = pet.Name,
                    ["type"] = (int)pet.Type,
                    ["breed"] = pet.Breed ?? "",
                    ["age"] = pet.Age,
                    ["weight"] = pet.Weight,
                    ["gender"] = pet.Gender ?? "",
                    ["color"] = pet.Color ?? "",
                    ["description"] = pet.Description ?? "",
                    ["status"] = (int)pet.Status,
                    ["imageUrl"] = pet.ImageUrl ?? "",
                    ["arrivalDate"] = pet.ArrivalDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["adoptionDate"] = pet.AdoptionDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                    ["vaccinated"] = pet.Vaccinated,
                    ["neutered"] = pet.Neutered,
                    ["specialNeeds"] = pet.SpecialNeeds ?? "",
                    ["adoptionFee"] = pet.AdoptionFee,
                    ["createdAt"] = pet.CreatedAt,
                    ["updatedAt"] = pet.UpdatedAt
                };

                var reference = _database.GetReference(_petsCollection).Child(pet.Id.ToString());
                await reference.SetValueAsync(petData);
                Log($"Pet {pet.Name} synced successfully.");
#else
                await Task.Delay(100);
                Log($"Firebase not available - pet {pet.Name} not synced.");
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Sync pet error: {ex.Message}");
                throw;
            }
        }

        public async Task<Pet> GetPetFromCloudAsync(int petId)
        {
            if (!IsInitialized || !_enableFirebase) return null;

            try
            {
                Log($"Getting pet {petId} from cloud...");

#if USE_FIREBASE
                var reference = _database.GetReference(_petsCollection).Child(petId.ToString());
                var snapshot = await reference.GetValueAsync();

                if (snapshot.Exists)
                {
                    var petData = snapshot.Value as Dictionary<string, object>;
                    return ParsePetFromDictionary(petData);
                }

                Log($"Pet {petId} not found in cloud.");
                return null;
#else
                await Task.Delay(100);
                Log("Firebase not available - cannot get pet from cloud.");
                return null;
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Get pet error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Pet>> GetAllPetsFromCloudAsync()
        {
            var pets = new List<Pet>();

            if (!IsInitialized || !_enableFirebase) return pets;

            try
            {
                Log("Getting all pets from cloud...");

#if USE_FIREBASE
                var reference = _database.GetReference(_petsCollection);
                var snapshot = await reference.GetValueAsync();

                if (snapshot.Exists)
                {
                    var petsData = snapshot.Value as Dictionary<string, object>;
                    foreach (var petEntry in petsData)
                    {
                        var petData = petEntry.Value as Dictionary<string, object>;
                        var pet = ParsePetFromDictionary(petData);
                        if (pet != null)
                        {
                            pets.Add(pet);
                        }
                    }
                }

                Log($"Retrieved {pets.Count} pets from cloud.");
#else
                await Task.Delay(100);
                Log("Firebase not available - cannot get pets from cloud.");
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Get all pets error: {ex.Message}");
            }

            return pets;
        }

        public async Task SyncAdoptionRecordToCloudAsync(AdoptionRecord record)
        {
            if (!IsInitialized || !_enableFirebase) return;

            try
            {
                Log($"Syncing adoption record for pet {record.PetId} to cloud...");

#if USE_FIREBASE
                var recordData = new Dictionary<string, object>
                {
                    ["id"] = record.Id,
                    ["petId"] = record.PetId,
                    ["adopterName"] = record.AdopterName,
                    ["adopterPhone"] = record.AdopterPhone ?? "",
                    ["adopterEmail"] = record.AdopterEmail ?? "",
                    ["adopterAddress"] = record.AdopterAddress ?? "",
                    ["adopterIdCard"] = record.AdopterIdCard ?? "",
                    ["hasExperience"] = record.HasExperience,
                    ["hasOtherPets"] = record.HasOtherPets,
                    ["livingSituation"] = record.LivingSituation ?? "",
                    ["reasonForAdoption"] = record.ReasonForAdoption ?? "",
                    ["status"] = (int)record.Status,
                    ["applicationDate"] = record.ApplicationDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["approvalDate"] = record.ApprovalDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                    ["approvedBy"] = record.ApprovedBy ?? "",
                    ["notes"] = record.Notes ?? "",
                    ["adoptionFeePaid"] = record.AdoptionFeePaid,
                    ["createdAt"] = record.CreatedAt,
                    ["updatedAt"] = record.UpdatedAt
                };

                var reference = _database.GetReference(_adoptionsCollection).Child(record.Id.ToString());
                await reference.SetValueAsync(recordData);
                Log($"Adoption record synced successfully.");
#else
                await Task.Delay(100);
                Log("Firebase not available - adoption record not synced.");
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Sync adoption record error: {ex.Message}");
                throw;
            }
        }

        public async Task<string> UploadImageAsync(byte[] imageData, string fileName)
        {
            if (!IsInitialized || !_enableFirebase) return null;

            try
            {
                Log($"Uploading image {fileName}...");

#if USE_FIREBASE
                var storageReference = _storage.RootReference.Child("pet_images").Child(fileName);
                var metadata = new MetadataChange
                {
                    ContentType = "image/jpeg"
                };

                await storageReference.PutBytesAsync(imageData, metadata);
                var downloadUrl = await storageReference.GetDownloadUrlAsync();

                Log($"Image uploaded: {downloadUrl}");
                return downloadUrl.ToString();
#else
                await Task.Delay(100);
                Log("Firebase not available - image not uploaded.");
                return null;
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Upload image error: {ex.Message}");
                return null;
            }
        }

        public async Task<byte[]> DownloadImageAsync(string imageUrl)
        {
            if (!IsInitialized || !_enableFirebase) return null;

            try
            {
                Log($"Downloading image from {imageUrl}...");

#if USE_FIREBASE
                var storageReference = _storage.GetReferenceFromUrl(imageUrl);
                const long maxAllowedSize = 10 * 1024 * 1024;
                var imageBytes = await storageReference.GetBytesAsync(maxAllowedSize);

                Log("Image downloaded successfully.");
                return imageBytes;
#else
                await Task.Delay(100);
                Log("Firebase not available - image not downloaded.");
                return null;
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Download image error: {ex.Message}");
                return null;
            }
        }

        public async Task DeletePetFromCloudAsync(int petId)
        {
            if (!IsInitialized || !_enableFirebase) return;

            try
            {
                Log($"Deleting pet {petId} from cloud...");

#if USE_FIREBASE
                var reference = _database.GetReference(_petsCollection).Child(petId.ToString());
                await reference.RemoveValueAsync();
                Log($"Pet {petId} deleted from cloud.");
#else
                await Task.Delay(100);
                Log("Firebase not available - pet not deleted.");
#endif
            }
            catch (Exception ex)
            {
                OnFirebaseError?.Invoke(ex.Message);
                Debug.LogError($"[FirebaseManager] Delete pet error: {ex.Message}");
                throw;
            }
        }

#if USE_FIREBASE
        private Pet ParsePetFromDictionary(Dictionary<string, object> data)
        {
            if (data == null) return null;

            return new Pet
            {
                Id = Convert.ToInt32(data["id"]),
                Name = data["name"]?.ToString(),
                Type = (PetType)Convert.ToInt32(data["type"]),
                Breed = data["breed"]?.ToString(),
                Age = Convert.ToInt32(data["age"]),
                Weight = Convert.ToSingle(data["weight"]),
                Gender = data["gender"]?.ToString(),
                Color = data["color"]?.ToString(),
                Description = data["description"]?.ToString(),
                Status = (PetStatus)Convert.ToInt32(data["status"]),
                ImageUrl = data["imageUrl"]?.ToString(),
                ArrivalDate = DateTime.Parse(data["arrivalDate"]?.ToString()),
                AdoptionDate = !string.IsNullOrEmpty(data["adoptionDate"]?.ToString())
                    ? DateTime.Parse(data["adoptionDate"].ToString())
                    : (DateTime?)null,
                Vaccinated = Convert.ToBoolean(data["vaccinated"]),
                Neutered = Convert.ToBoolean(data["neutered"]),
                SpecialNeeds = data["specialNeeds"]?.ToString(),
                AdoptionFee = Convert.ToSingle(data["adoptionFee"]),
                CreatedAt = data["createdAt"]?.ToString(),
                UpdatedAt = data["updatedAt"]?.ToString()
            };
        }
#else
        private Pet ParsePetFromDictionary(Dictionary<string, object> data)
        {
            return null;
        }
#endif

        public string GetCurrentUserId()
        {
            if (!IsInitialized || !_enableFirebase) return null;

#if USE_FIREBASE
            return _auth.CurrentUser?.UserId;
#else
            return "simulated_user_id";
#endif
        }

        public bool IsUserSignedIn()
        {
            if (!IsInitialized || !_enableFirebase) return false;

#if USE_FIREBASE
            return _auth.CurrentUser != null;
#else
            return true;
#endif
        }

        public void SignOut()
        {
            if (!IsInitialized || !_enableFirebase) return;

#if USE_FIREBASE
            _auth.SignOut();
            Log("User signed out.");
#endif
        }

        private void Log(string message)
        {
            if (GameMain.Instance?.IsDebugMode ?? false)
            {
                Debug.Log($"[FirebaseManager] {message}");
            }
        }
    }
}
