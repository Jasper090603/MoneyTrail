using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;

using Android.Content.PM;
using Microsoft.Maui.Authentication;

namespace MoneyTrail.Platforms.Android
{
    [Activity(Exported = true, NoHistory = true, LaunchMode = LaunchMode.SingleTop)]
    [IntentFilter(
        new[] { Intent.ActionView }, // Correct Intent Action
        Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, // Categories
        DataScheme = "com.googleusercontent.apps.418538579748-dmbgm0645u6g653ougcnvlti3oig3m7m", // Replace with your custom scheme (same as in your Google OAuth redirect URI)
        DataPath = "/oauth2redirect", // Replace with the host part of your redirect URI
        AutoVerify = true)] // Ensures that the system tries to match this URI scheme to your app
    public class WebAuthenticationCallbackActivity : WebAuthenticatorCallbackActivity
    {
        // Your class may remain empty, the activity does the work of handling redirects
    }
}
