namespace IdanMarkovApp.Service.DBService.Firebase
{
    /// <summary>
    /// Firebase project configuration. Fill these in with the values from your own
    /// Firebase Console (Project Settings -> General -> Your apps -> Web API Key,
    /// and Realtime Database -> the database URL).
    ///
    /// Until these are filled in, sign-in / sign-up / database calls will throw
    /// an InvalidOperationException with a clear message instead of silently
    /// hitting someone else's Firebase project.
    /// </summary>
    public static class FirebaseConfig
    {
        // Firebase Authentication - Web API Key
        // Firebase Console -> Project Settings -> General -> Web API Key
        public const string ApiKey = "AIzaSyCvMm49VD7H6FvdrVmRM17GYLHlZfThgrU";

        // Firebase Authentication - Auth Domain
        // Usually: <your-project-id>.firebaseapp.com
        public const string AuthDomain = "hobbyt-d85cd.firebaseapp.com";

        // Firebase Realtime Database URL
        // Usually: https://<your-project-id>-default-rtdb.<region>.firebasedatabase.app/
        // Make sure the trailing slash is included.
        public const string DatabaseUrl = "https://hobbyt-d85cd-default-rtdb.europe-west1.firebasedatabase.app/";

        /// <summary>
        /// Throws if the config hasn't been filled in. Called by the Firebase
        /// services in their constructors so the failure happens up front with
        /// a clear message.
        /// </summary>
        public static void EnsureConfigured()
        {
            if (string.IsNullOrWhiteSpace(ApiKey)
                || string.IsNullOrWhiteSpace(AuthDomain)
                || string.IsNullOrWhiteSpace(DatabaseUrl))
            {
                throw new System.InvalidOperationException(
                    "Firebase is not configured. Open " +
                    "Service/DBService/Firebase/FirebaseConfig.cs and fill in " +
                    "ApiKey, AuthDomain, and DatabaseUrl from your Firebase Console.");
            }
        }
    }
}
