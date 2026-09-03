using Google.Api.Gax;
using Google.Cloud.Firestore;
using myapp.Models;

namespace myapp.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _db;
        private const string ContentCollection = "content";
        private const string UsersCollection = "users";
        private const string DateRequestsCollection = "dateRequests";

        public FirestoreService(string projectId)
        {
            // EmulatorOrProduction lets local dev point at the Firestore emulator via the standard
            // FIRESTORE_EMULATOR_HOST env var, while behaving exactly like FirestoreDb.Create in
            // production (where that variable is never set).
            _db = new FirestoreDbBuilder
            {
                ProjectId = projectId,
                EmulatorDetection = EmulatorDetection.EmulatorOrProduction,
            }.Build();
        }

        // ====== Content Methods ======
        public async Task<Dictionary<string, object>?> GetContentAsync()
        {
            DocumentReference docRef = _db.Collection(ContentCollection).Document("landingPage");
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();
            return snapshot.Exists ? snapshot.ToDictionary() : null;
        }

        public async Task UpdateContentAsync(Dictionary<string, object> content)
        {
            DocumentReference docRef = _db.Collection(ContentCollection).Document("landingPage");
            await docRef.SetAsync(content, SetOptions.MergeAll);
        }

        // ====== User Methods ======
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            CollectionReference usersRef = _db.Collection(UsersCollection);
            Query query = usersRef.WhereEqualTo(nameof(User.Username), username);
            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            if (snapshot.Count == 0)
            {
                return null;
            }

            return snapshot.Documents[0].ConvertTo<User>();
        }

        public async Task RegisterUserAsync(User user)
        {
            await _db.Collection(UsersCollection).AddAsync(user);
        }

        // ====== Date Request Methods ======
        public async Task<DateRequest> CreateDateRequestAsync(DateRequest dateRequest)
        {
            dateRequest.CreatedAt = Timestamp.GetCurrentTimestamp();
            dateRequest.Status = string.IsNullOrEmpty(dateRequest.Status) ? "pending" : dateRequest.Status;

            DocumentReference docRef = await _db.Collection(DateRequestsCollection).AddAsync(dateRequest);
            dateRequest.Id = docRef.Id;
            return dateRequest;
        }

        public async Task<List<DateRequest>> GetDateRequestsAsync()
        {
            Query query = _db.Collection(DateRequestsCollection).OrderByDescending(nameof(DateRequest.CreatedAt));
            QuerySnapshot snapshot = await query.GetSnapshotAsync();
            return snapshot.Documents.Select(doc => doc.ConvertTo<DateRequest>()).ToList();
        }

        public async Task<bool> UpdateDateRequestStatusAsync(string id, string status)
        {
            DocumentReference docRef = _db.Collection(DateRequestsCollection).Document(id);
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();
            if (!snapshot.Exists)
            {
                return false;
            }

            await docRef.UpdateAsync(nameof(DateRequest.Status), status);
            return true;
        }
    }
}
