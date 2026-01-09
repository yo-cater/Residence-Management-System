using Residence_Management_System.models;
using Microsoft.AspNetCore.Mvc;
using Google.Cloud.Firestore;

namespace Residence_Management_System.services
{
    public class Firestore_Serv
    {
        private readonly FirestoreDb _firestoreDb;

        public Firestore_Serv(FirestoreDb firestoreDb)
        {
            _firestoreDb = firestoreDb;
        }

        public async Task AddUserAsync(System_Users user)
        {
            var usersCollection = _firestoreDb.Collection("users");
            var docRef = usersCollection.Document(user.Email); // use email as doc ID
            await docRef.SetAsync(new
            {
                user.Name,
                user.Surname,
                user.Email,
                user.Phone,
                user.Password,
                user.UserType,
                user.MaintenanceType,
                user.Address,
                CreatedAt = Timestamp.GetCurrentTimestamp()
            });
        }
    }
}
