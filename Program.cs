using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml.Linq;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const int port = 8888;
string xmlPath = Path.Combine(AppContext.BaseDirectory, "regions.xml");

EnsureXmlExists(xmlPath);
Dictionary<string, string> regions = LoadRegionsFromXml(xmlPath);

using UdpClient udpServer = new UdpClient(port);
Console.WriteLine($"UDP-сервер запущено на порту {port}. Очікування запитів...");

while (true)
{
    try
    {
        IPEndPoint clientEndPoint = new IPEndPoint(IPAddress.Any, 0);
        byte[] receivedBytes = udpServer.Receive(ref clientEndPoint);
        string plateNumber = Encoding.UTF8.GetString(receivedBytes).Trim().ToUpper();

        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Отримано номер '{plateNumber}' від {clientEndPoint}");

        string responseMessage = GetRegionByPlate(plateNumber, regions);

        byte[] responseBytes = Encoding.UTF8.GetBytes(responseMessage);
        udpServer.Send(responseBytes, responseBytes.Length, clientEndPoint);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

static void EnsureXmlExists(string path)
{
    if (File.Exists(path)) return;

    string defaultXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <Regions>
          <Region code="AA" name="м. Київ" />
          <Region code="KA" name="м. Київ" />
          <Region code="AB" name="Вінницька область" />
          <Region code="KB" name="Вінницька область" />
          <Region code="AC" name="Волинська область" />
          <Region code="KC" name="Волинська область" />
          <Region code="AE" name="Дніпропетровська область" />
          <Region code="KE" name="Дніпропетровська область" />
          <Region code="AH" name="Донецька область" />
          <Region code="KH" name="Донецька область" />
          <Region code="AI" name="Київська область" />
          <Region code="KI" name="Київська область" />
          <Region code="AK" name="Автономна Республіка Крим" />
          <Region code="KK" name="Автономна Республіка Крим" />
          <Region code="AM" name="Житомирська область" />
          <Region code="KM" name="Житомирська область" />
          <Region code="AO" name="Закарпатська область" />
          <Region code="KO" name="Закарпатська область" />
          <Region code="AP" name="Запорізька область" />
          <Region code="KP" name="Запорізька область" />
          <Region code="AT" name="Івано-Франківська область" />
          <Region code="KT" name="Івано-Франківська область" />
          <Region code="AX" name="Харківська область" />
          <Region code="KX" name="Харківська область" />
          <Region code="BA" name="Кіровоградська область" />
          <Region code="HA" name="Кіровоградська область" />
          <Region code="BB" name="Луганська область" />
          <Region code="HB" name="Луганська область" />
          <Region code="BC" name="Львівська область" />
          <Region code="HC" name="Львівська область" />
          <Region code="BE" name="Миколаївська область" />
          <Region code="HE" name="Миколаївська область" />
          <Region code="BH" name="Одеська область" />
          <Region code="HH" name="Одеська область" />
          <Region code="BI" name="Полтавська область" />
          <Region code="HI" name="Полтавська область" />
          <Region code="BK" name="Рівненська область" />
          <Region code="HK" name="Рівненська область" />
          <Region code="BM" name="Сумська область" />
          <Region code="HM" name="Сумська область" />
          <Region code="BO" name="Тернопільська область" />
          <Region code="HO" name="Тернопільська область" />
          <Region code="BT" name="Херсонська область" />
          <Region code="HT" name="Херсонська область" />
          <Region code="BX" name="Хмельницька область" />
          <Region code="HX" name="Хмельницька область" />
          <Region code="CA" name="Черкаська область" />
          <Region code="IA" name="Черкаська область" />
          <Region code="CB" name="Чернігівська область" />
          <Region code="IB" name="Чернігівська область" />
          <Region code="CE" name="Чернівецька область" />
          <Region code="IE" name="Чернівецька область" />
          <Region code="CH" name="м. Севастополь" />
          <Region code="IH" name="м. Севастополь" />
        </Regions>
        """;
    File.WriteAllText(path, defaultXml, Encoding.UTF8);
}

static Dictionary<string, string> LoadRegionsFromXml(string path)
{
    var dict = new Dictionary<string, string>();
    XDocument doc = XDocument.Load(path);
    foreach (var elem in doc.Descendants("Region"))
    {
        string? code = elem.Attribute("code")?.Value.ToUpper();
        string? name = elem.Attribute("name")?.Value;
        if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(name))
        {
            dict[code] = name;
        }
    }
    return dict;
}

static string GetRegionByPlate(string plate, Dictionary<string, string> regions)
{
    if (plate.Length < 2)
    {
        return "Помилка: номер занадто короткий (потрібно мінімум 2 перші літери).";
    }

    string prefix = NormalizeLetters(plate.Substring(0, 2));

    if (regions.TryGetValue(prefix, out string? regionName))
    {
        return $"Код {prefix}: {regionName}";
    }

    return $"Область для коду '{prefix}' не знайдена.";
}

static string NormalizeLetters(string code)
{
    return code
        .Replace('А', 'A')
        .Replace('В', 'B')
        .Replace('Е', 'E')
        .Replace('І', 'I')
        .Replace('К', 'K')
        .Replace('М', 'M')
        .Replace('Н', 'H')
        .Replace('О', 'O')
        .Replace('Р', 'P')
        .Replace('С', 'C')
        .Replace('Т', 'T')
        .Replace('Х', 'X');
}
