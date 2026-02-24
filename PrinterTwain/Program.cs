using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Newtonsoft.Json;
using Saraff.Twain;

namespace PrinterTwain
{
    internal class Program
    {
        private static Twain32 _twain;
        private static List<Scanner> _scanners = new List<Scanner>();

        [STAThread]
        private static void Main(string[] args)
        {
            _twain = new Twain32();
            _twain.OpenDSM();
            Console.WriteLine($"DefaultSource:{_twain.GetDefaultSource()}");
            InitSetting();
        }

        public static void InitSetting()
        {
            //_twain.SelectSource();
            var config = new XmlConfig();
            Debug.WriteLine("SelectSource");
            var sources = GetSourcesCore();
            if (sources == null) return;
            Debug.WriteLine($"Source Count:{sources.Count}");
            var scannerList = config.Read("Scanners");
            if (!string.IsNullOrEmpty(scannerList))
                _scanners = JsonConvert.DeserializeObject<List<Scanner>>(scannerList);
            // 如果发现存在相同Id的数据，将数据重新清空
            if (_scanners.GroupBy(x => x.Id).Any(g => g.Count() > 1)) _scanners.Clear();
            foreach (var t in sources)
            {
                Debug.WriteLine($"Source Name: {t.Name};Source ID: {t.Id}");
                var scanner = new Scanner
                {
                    Name = t.Name,
                    Id = t.Id
                };
                if (_scanners != null)
                    if (_scanners.Any(x => x.Id == scanner.Id) && _scanners.Any(s => s.Name == scanner.Name))
                        continue;


                var xResolutions = new List<string>();
                if (scanner.Name.Contains("WIA"))
                {
                    scanner.Resolutions = xResolutions;
                    _scanners?.Add(scanner);
                    continue;
                }

                var capValues = GetCapsCore(t);
                if (capValues != null)
                    for (var i = 0; i < capValues[TwCap.XResolution].Count; i++)
                        if (int.Parse(capValues[TwCap.XResolution][i].ToString()) == 100)
                        {
                            xResolutions.Add(capValues[TwCap.XResolution][i].ToString());
                            Debug.WriteLine($"XResolution：{capValues[TwCap.XResolution][i]}");
                        }
                        else if (int.Parse(capValues[TwCap.XResolution][i].ToString()) == 200)
                        {
                            xResolutions.Add(capValues[TwCap.XResolution][i].ToString());
                            Debug.WriteLine($"XResolution：{capValues[TwCap.XResolution][i]}");
                        }
                        else if (int.Parse(capValues[TwCap.XResolution][i].ToString()) == 300)
                        {
                            xResolutions.Add(capValues[TwCap.XResolution][i].ToString());
                            Debug.WriteLine($"XResolution：{capValues[TwCap.XResolution][i]}");
                        }
                        else if (int.Parse(capValues[TwCap.XResolution][i].ToString()) == 600)
                        {
                            xResolutions.Add(capValues[TwCap.XResolution][i].ToString());
                            Debug.WriteLine($"XResolution：{capValues[TwCap.XResolution][i]}");
                            break;
                        }

                scanner.Resolutions = xResolutions;
                _scanners?.Add(scanner);
                //for (int i = 0; i < capValues[TwCap.YResolution].Count; i++)
                //{
                //    log.Info($"YResolution：{capValues[TwCap.YResolution][i].ToString()}");
                //}
                //for (int i = 0; i < capValues[TwCap.IPixelType].Count; i++)
                //{
                //    log.Info($"IPixelType：{capValues[TwCap.IPixelType][i].ToString()}");
                //}
                //for (int i = 0; i < capValues[TwCap.IXferMech].Count; i++)
                //{
                //    log.Info($"IXferMech：{capValues[TwCap.IXferMech][i].ToString()}");
                //}
                //for (int i = 0; i < capValues[TwCap.ImageFileFormat].Count; i++)
                //{
                //    log.Info($"ImageFileFormat：{capValues[TwCap.ImageFileFormat][i].ToString()}");
                //}
            }

            config.Update("Scanners", JsonConvert.SerializeObject(_scanners));
        }

        private static Collection<Source> GetSourcesCore()
        {
            try
            {
                var result = new Collection<Source>();
                for (var i = 0; i < _twain.SourcesCount; i++)
                {
                    Console.WriteLine($"Name:{_twain.GetSourceProductName(i)}");
                    result.Add(new Source
                    {
                        Id = i,
                        Name = _twain.GetSourceProductName(i)
                    });
                }

                Console.WriteLine($"_result:{result.Count}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetSourcesCore：{ex.Message}");
            }

            return null;
        }

        private static Dictionary<TwCap, Twain32.Enumeration> GetCapsCore(Source source)
        {
            try
            {
                _twain.CloseDataSource();
                _twain.SourceIndex = source.Id;
                _twain.OpenDataSource();
                var capValues = new Dictionary<TwCap, Twain32.Enumeration>
                {
                    { TwCap.XResolution, null },
                    { TwCap.YResolution, null },
                    { TwCap.IPixelType, null },
                    { TwCap.IXferMech, null },
                    { TwCap.ImageFileFormat, null }
                };
                // this._capValues[TwCap.SupportedSizes] = twain.Capabilities.SupportedSizes.Get();
                capValues[TwCap.XResolution] = _twain.Capabilities.XResolution.Get();
                //capValues[TwCap.YResolution] = _twain.Capabilities.YResolution.Get();
                //capValues[TwCap.IPixelType] = _twain.Capabilities.PixelType.Get();
                //capValues[TwCap.IXferMech] = _twain.Capabilities.XferMech.Get();
                //capValues[TwCap.ImageFileFormat] = _twain.Capabilities.ImageFileFormat.Get();
                _twain.CloseDataSource();
                return capValues;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }

    public class Source
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }

    public class Scanner
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public List<string> Resolutions { get; set; }
    }
}