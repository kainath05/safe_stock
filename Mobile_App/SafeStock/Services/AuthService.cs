using Firebase.Auth.Providers;
using Firebase.Auth;
using SafeStock.Config;

namespace SafeStock.Services
{
    public class AuthService
    {
        private Settings _settings;
        public FirebaseAuthClient Client { get; private set; }
        public UserCredential UserCredential { get; set; }


        /// <summary>
        /// Initializes the AuthService with configuration settings and creates the Firebase Auth client.
        /// Configures the authentication providers and API details for connecting to Firebase.
        /// </summary>
        /// <param name="settings">Settings containing Firebase API key and domain.</param>
        public AuthService(Settings settings)
        {

            _settings = settings;
            // Creating the auth client usind the configuration strings. 
            var authConfig = new FirebaseAuthConfig()
            {
                ApiKey = _settings.FireBaseApiKey,
                AuthDomain = _settings.FireBaseAuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                new EmailProvider()
                }
            };
            Client = new FirebaseAuthClient(authConfig);
        }
    }
}
