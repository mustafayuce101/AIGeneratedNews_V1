export default function SettingsPage() {
  return (
    <div className="p-8">
      <h1 className="text-2xl font-bold text-gray-900 mb-6">Settings</h1>
      <div className="bg-white rounded-xl border border-gray-200 p-6 max-w-lg">
        <h2 className="font-semibold text-gray-800 mb-4">API Configuration</h2>
        <p className="text-sm text-gray-500 mb-2">Backend URL: <code className="bg-gray-100 px-1 rounded">http://localhost:5147</code></p>
        <p className="text-sm text-gray-500 mb-2">Swagger docs: <a href="http://localhost:5147/swagger" target="_blank" className="text-blue-600 underline">http://localhost:5147/swagger</a></p>
        <p className="text-sm text-gray-500">To configure OpenAI, PostgreSQL or change JWT settings, edit <code className="bg-gray-100 px-1 rounded">appsettings.json</code> in the API project.</p>
      </div>
    </div>
  );
}
