// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.Text.Json;

HashSet<string> sourceExtensions = new HashSet<string>([".cpp"]);
bool compileError = false;

BuildProject();
void BuildProject()
{
    BuildConfig config = GetConfig();
    CreateOutDir(config.OutPath);
    HashSet<string> sources = GetSources(config.Sources);
    ExcludeUpToDate(sources);
    CompileSources(sources.ToArray(), config.CppVersion, config.OutPath);
    HashSet<string> objects = GetObjects(config.OutPath);
    LinkObjects(config.Name, config.OutPath, objects, config.OutputType);
    Console.WriteLine("Build Process Complete");
    while(true)
    {
        
    }
}

BuildConfig GetConfig()
{
    string configPath = Path.GetFullPath(@"./BuildConfig.json");
    if (File.Exists(configPath))
    {
        string json;
        using (StreamReader reader = new StreamReader(configPath))
        {
            json = reader.ReadToEnd();
            reader.Close();
        }
        BuildConfig config = JsonSerializer.Deserialize<BuildConfig>(json);
        return config;
    }
    Console.WriteLine("BuildConfig.json does not exist");
    while(true)
    {
        
    }
}
HashSet<string> GetSources(string[] sourcesPaths)
{
    Queue<string> paths = new Queue<string>(sourcesPaths);
    HashSet<string> sources = new HashSet<string>();

    string sPath;
    Console.WriteLine("Found Source Files");
    while (paths.TryDequeue(out sPath))
    {
        string absoluteSourcePath = Path.GetFullPath(sPath);
        foreach (string directory in Directory.GetDirectories(sPath))
        {
            paths.Enqueue(directory);
        }
        foreach (string filePath in Directory.GetFiles(absoluteSourcePath))
        {
            string extension = Path.GetExtension(filePath);
            if(sourceExtensions.Contains(extension))
            {
                sources.Add(filePath);
                Console.WriteLine(filePath);
            }
        }
    }
    return sources;
}
HashSet<string> GetObjects(string outPath)
{
    string absoluteOutPath = Path.GetFullPath(outPath);
    HashSet<string> objects = new HashSet<string>();
    foreach(string file in Directory.GetFiles(absoluteOutPath))
    {
        if (Path.GetExtension(file) == ".o")
        {
            objects.Add(file);
        }
    }
    return objects;
}
void ExcludeUpToDate(HashSet<string> sources)
{

}
void UpdateSources(HashSet<string> sources)
{
    
}

void CompileSources(string[] sources, string version, string  output)
{
    string absOutPath = Path.GetFullPath(output);
    foreach (string source in sources)
    {
        string name = Path.GetFileNameWithoutExtension(source);
        Console.WriteLine($"Compiling: {name}");
        string arg = @$"/C g++ -o {absOutPath}\{name}.o -c {source} -std=c++{version}";
        CompileProcess(arg);
    }
    if (compileError)
    {
        Console.WriteLine("A compile error has occured");
        while (true)
        {

        }
    }
    Console.WriteLine("Compilation completed succesfully.");
}
void CreateOutDir(string outPath)
{
    string outDirPath = Path.GetFullPath(outPath + @"\build");
    Directory.CreateDirectory(outDirPath);
}
void CompileProcess(string arg)
{
    Process compP = new Process();
    ProcessStartInfo comPInfo = new ProcessStartInfo();
    comPInfo.WindowStyle = ProcessWindowStyle.Normal;
    comPInfo.FileName = "cmd.exe";
    comPInfo.Arguments = arg;
    compP.StartInfo = comPInfo;
    compP.ErrorDataReceived += new DataReceivedEventHandler(compileErrorOccured);
    compP.Start();
    compP.WaitForExit();
    
}
void compileErrorOccured(object send,DataReceivedEventArgs arg)
{
    compileError = true;
}
void LinkObjects(string outName, string outPath, HashSet<string> objectFiles, string extension)
{
    Console.WriteLine();
    Console.WriteLine("Linking...");
    string absoluteOutPath = Path.GetFullPath(outPath);

    string arg = @$"/C g++ -o {absoluteOutPath}\build\{outName}.{extension}";
    foreach (string objectFile in objectFiles)
    {
        arg += $" {objectFile}";
    }
    Process compP = new Process();
    ProcessStartInfo comPInfo = new ProcessStartInfo();
    comPInfo.WindowStyle = ProcessWindowStyle.Normal;
    comPInfo.FileName = "cmd.exe";
    comPInfo.Arguments = arg;
    compP.StartInfo = comPInfo;
    compP.ErrorDataReceived += new DataReceivedEventHandler(compileErrorOccured);
    compP.Start();
    compP.WaitForExit();
    if(compileError)
    {
        Console.WriteLine("A compile error has occured");
        while(true)
        {
            
        }
    }
}

public struct BuildConfig
{
    private string? _name;
    private string? _outPath;
    private string? _type;
    private string? _version;
    private string[]? _sources;
    private string[]? _headers;
    private string[]? _dlls;

    public string? Name
    {
        get { return _name; }
        set { _name = value; }
    }

        public string? OutPath
    {
        get { return _outPath; }
        set { _outPath = value; }
    }

        public string? CppVersion
    {
        get { return _version; }
        set { _version = value; }
    }

        public string? OutputType
    {
        get { return _type; }
        set { _type = value; }
    }

        public string[]? Sources
    {
        get { return _sources; }
        set { _sources = value; }
    }

    public string[]? Dlls
    {
        get { return _dlls; }
        set { _dlls = value; }
    }
    public string[]? Headers
    {
        get { return _headers; }
        set { _headers = value; }
    }
}