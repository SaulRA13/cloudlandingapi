using Google.Cloud.Firestore;
using myapp.Models;

namespace myapp.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _db;
        private const string ContentCollection = "content";
        private const string UsersCollection = "users";

        public FirestoreService(string projectId)
        {
            _db = FirestoreDb.Create(projectId);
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
    }
}
