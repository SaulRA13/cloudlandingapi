
using Google.Cloud.Firestore;
using System.Threading.Tasks;

namespace myapp.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _firestoreDb;
        private const string CollectionName = "content";
        private const string DocumentName = "landingPage";

        public FirestoreService(string projectId)
        {
            _firestoreDb = FirestoreDb.Create(projectId);
        }

        public async Task<object> GetContentAsync()
        {
            var document = await _firestoreDb.Collection(CollectionName).Document(DocumentName).GetSnapshotAsync();
            if (document.Exists)
            {
                return document.ToDictionary();
            }
            return null;
        }

        public async Task UpdateContentAsync(object content)
        {
            var documentRef = _firestoreDb.Collection(CollectionName).Document(DocumentName);
            await documentRef.SetAsync(content);
        }
    }
}
