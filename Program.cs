using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;

// === Create builder ===
var builder = WebApplication.CreateBuilder(args);

// === Firebase & Firestore setup ===
string fileName = "reshelp-ba48b-firebase-adminsdk-fbsvc-68be648d8b.json";
string serviceAccountPath = Path.Combine(AppContext.BaseDirectory, fileName);

// Initialize Firebase Admin only if it doesn't exist
FirebaseApp firebaseApp;
if (FirebaseApp.DefaultInstance == null)
{
    firebaseApp = FirebaseApp.Create(new AppOptions
    {
        Credential = GoogleCredential.FromFile(serviceAccountPath)
    });
}
else
{
    firebaseApp = FirebaseApp.DefaultInstance;
}

// Set environment variable for Firestore SDK
Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", serviceAccountPath);
var firestoreDb = FirestoreDb.Create("reshelp-ba48b");

// === Register services ===
builder.Services.AddSingleton(firestoreDb);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// === Configure CORS ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// === Build app ===
var app = builder.Build();

// === Middleware ===
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");

// Add detailed error logging
try
{
    app.MapControllers();
    Console.WriteLine("Controllers mapped successfully!");
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("=== ReflectionTypeLoadException ===");
    Console.WriteLine($"Types: {ex.Types?.Length}");
    Console.WriteLine("\n=== Loader Exceptions ===");
    if (ex.LoaderExceptions != null)
    {
        foreach (var loaderException in ex.LoaderExceptions)
        {
            Console.WriteLine($"\n{loaderException?.GetType().Name}: {loaderException?.Message}");
            if (loaderException?.InnerException != null)
            {
                Console.WriteLine($"  Inner: {loaderException.InnerException.Message}");
            }
        }
    }
    throw;
}
catch (Exception ex)
{
    Console.WriteLine($"=== Other Exception ===");
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    Console.WriteLine($"Stack: {ex.StackTrace}");
    throw;
}

app.Run();