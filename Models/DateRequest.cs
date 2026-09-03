using Google.Cloud.Firestore;

namespace myapp.Models
{
    [FirestoreData]
    public class DateRequest
    {
        [FirestoreDocumentId]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Activity { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Subcategory { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Day { get; set; } = string.Empty;

        [FirestoreProperty]
        public string PickupTime { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Notes { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Status { get; set; } = "pending";

        [FirestoreProperty]
        public Timestamp CreatedAt { get; set; }
    }
}
