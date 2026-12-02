using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Nodes;

/*
string jsonContent = File.ReadAllText("FileJSON.json");
Console.WriteLine(jsonContent);

string[] txtContent = File.ReadAllLines("FIleText.txt");

foreach (var line in txtContent)
{
    Console.WriteLine(line);
}
*/

//FileInfo fileInfo = new FileInfo("FileJSON.json");

//Console.WriteLine(fileInfo.FullName);

string jsonContent = File.ReadAllText("FileJSON.json");

