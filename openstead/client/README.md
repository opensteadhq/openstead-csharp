# Openstead .NET SDK

Use the project URL and publishable key from Openstead Studio.

```csharp
using Openstead;

var openstead = OpensteadClient.Create(projectUrl, publishableKey);
await openstead.InitializeAsync();
```

The client exposes the Data API, Auth, Storage, Realtime, and Functions.
