using Firebase.Auth.Providers;
using Firebase.Auth;
using SafeStock.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Services
{
    public class AuthService
    {
        private Settings _settings;
        public FirebaseAuthClient Client { get; private set; }
        public UserCredential UserCredential { get; set; }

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
