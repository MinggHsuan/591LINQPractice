using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Media;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _591Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rentDatas = TaipeiRentalSeedData.GetListings();

            //簡單（1–4）
            //Q1:找出所有位於「大安區」且租金在 30,000 元以下的物件，依租金由低到高排列，回傳物件的區域、類型與租金。


            //var Q1 = rentDatas
            //    .FindAll(x => x.LocationDistrict == "大安區" && x.Rent <= 30000)
            //    .OrderByDescending(rent => rent.Rent);
            //Console.WriteLine("Q1:");
            //foreach (var data in Q1)
            //{
            //    Console.WriteLine($"區域:{data.LocationDistrict}||類型:{data.Type}||租金:{data.Rent}");
            //}

            //Q2:統計每種「建築型態」（BuildingType）各有幾筆物件，回傳型態名稱與數量。

            //var Q2 = rentDatas
            //    .GroupBy(type => type.BuildingType)
            //    .Select(data => new
            //    {
            //        type = data.Key,
            //        amount = data.Count()
            //    });
            //Console.WriteLine("Q2:");
            //foreach (var data in Q2)
            //{
            //    Console.WriteLine($"{data.type}共有{data.amount}間");
            //}

            //Q3:找出所有「可養寵物」且「有陽台」的整層住家，依坪數由大到小排列。

            //var Q3 = rentDatas
            //    .FindAll(x => x.Type == "整層住家" && x.AllowsPets == true && x.HasBalcony == true)
            //    .OrderByDescending(ping => ping.SizePing);
            //Console.WriteLine("Q3:");
            //foreach (var data in Q3)
            //{
            //    Console.WriteLine($"{data.LocationDistrict}有{(double)data.SizePing}坪的整層住家有陽台且可以養寵物");
            //}

            //Q4:計算全部 200 筆資料的平均租金、最高租金與最低租金。

            //var Q4 = rentDatas.Select(x => x.Rent);
            //Console.WriteLine("Q4:");
            //Console.WriteLine($"平均租金:{(double)Q4.Average()} 最高租金:{Q4.Max()} 最低租金:{Q4.Min()}");

            //中等（5–13）
            //Q5:以行政區為單位，計算各區的平均租金，並找出平均租金前三高的區域。 

            //var Q5 = rentDatas.GroupBy(District => District.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        averageRent = data.Average(rent => rent.Rent)
            //    })
            //    .OrderByDescending(order => order.averageRent)
            //    .Take(3)
            //    .ToList();

            //foreach (var item in Q5)
            //{
            //    Console.WriteLine($"區域:{item.area}||平均租金:{item.averageRent}");
            //}

            //Q6:找出各行政區中，租金最高的那筆物件（每區只取一筆），回傳區域名稱、物件類型與租金。

            //var Q6 = rentDatas.GroupBy(District => District.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        data = data.OrderByDescending(x => x.Rent).Take(1).First()
            //    }).ToList();
            //foreach (var item in Q6)
            //{
            //    Console.WriteLine($"區域:{item.area}||區域:{item.data.Type}||租金:{item.data.Rent}");
            //}

            //Q7:將所有物件依「類型」分組，並在每組內計算：物件數量、平均坪數、平均租金，最後依平均租金降序排列。

            //var Q7 = rentDatas.GroupBy(types => types.Type)
            //    .Select(type => new
            //    {
            //        type = type.Key,
            //        amount = type.Count(),
            //        averagePing = type.Average(ping => ping.SizePing),
            //        averageRent = type.Average(rent => rent.Rent)
            //    })
            //    .OrderByDescending(rent => rent.averageRent)
            //    .ToList();

            //foreach (var item in Q7)
            //{
            //    Console.WriteLine($"類型:{item.type} || 物件數量:{item.amount} || 平均坪數:{item.averagePing} || 平均租金:{item.averageRent}");
            //}

            //Q8:找出所有設備「全齊」的物件，定義為同時具備冷氣、洗衣機、冰箱、熱水器、網路、天然瓦斯，回傳這些物件的區域與租金。

            //var Q8 = rentDatas.FindAll(x => x.HasAC == true && x.HasWasher == true && x.HasFridge == true && x.HasWaterHeater == true && x.HasGas == true && x.HasInternet == true);
            //foreach (var item in Q8)
            //{
            //    Console.WriteLine($"區域:{item.LocationDistrict} || 租金:{item.Rent} ");
            //}

            //Q9:計算各行政區中「近捷運」物件與「非近捷運」物件的平均租金差距，依差距由大到小排列。

            //var Q9 = rentDatas.GroupBy(District => District.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        diff = data.Where(x => x.IsNearMRT == true).Average(rent => rent.Rent) - data.Where(x => x.IsNearMRT == false).Average(rent => rent.Rent),
            //        //nearMRT = data.Where(x => x.IsNearMRT == true).Average(rent => rent.Rent),
            //        //nonnearMRT = data.Where(x => x.IsNearMRT == false).Average(rent => rent.Rent),
            //    }).OrderByDescending(rent => rent.diff);

            //foreach (var item in Q9)
            //{
            //    Console.WriteLine($"區域:{item.area} || 平均租金差距:{item.diff} ");
            //}

            //Q10:找出在同一行政區內，相同類型（Type）的物件裡，租金排名在後 20 %（即最貴的那 20 %）的物件。

            //var Q10 = rentDatas.GroupBy(type => new { type.Type, type.LocationDistrict })
            //    .Select(data => new
            //    {
            //        area = data.Key.LocationDistrict,
            //        type = data.Key.Type,
            //        count = data.Count(),
            //        data = data.OrderByDescending(x => x.Rent).ToList()
            //    }).ToList();

            //foreach (var area in Q10)
            //{
            //    Console.WriteLine($"區域:{area.area} || 類型:{area.type} ");
            //    int takeCount = (int)Math.Round(area.count * 0.2, MidpointRounding.AwayFromZero);
            //    if (takeCount == 0)
            //    {
            //        takeCount = 1;
            //    }
            //    var items = area.data.Take(takeCount).ToList();
            //    foreach (var data in items)
            //    {
            //        Console.WriteLine($"租金:{data.Rent}");
            //    }
            //    Console.WriteLine("\n");
            //}

            //Q11:先將200資料隨機打散，再使用 Zip 將兩批資料（前 100 筆與後 100 筆）配對，找出每一對中租金較高的那筆，最後統計這 100 筆「勝出者」裡各行政區各出現幾次。

            //List<int> nums1 = new List<int>() { 1, 2, 3, 4, 5 };
            //List<int> nums2 = new List<int>() { 6, 7, 8, 9, 10 };

            //var result = nums1.Zip(nums2, (x, y) =>
            //{
            //    return x + y;
            //}).ToList();

            //Random random = new Random();
            //var Q11 = rentDatas.OrderBy(x => random.Next(0, rentDatas.Count)).ToList();
            //var front = Q11.Take(100).ToList();
            //var back = Q11.Skip(100).ToList();

            //var result = front.Zip(back, (x, y) =>
            //{
            //    return x.Rent > y.Rent ? x : y;
            //}).ToList();

            //var winList = result.GroupBy(District => District.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        count = data.Count(),
            //    }).ToList();

            //foreach (var item in winList)
            //{
            //    Console.WriteLine($"區域:{item.area} 出現{item.count}次");
            //}

            //Q12:找出所有行政區中，同時存在「雅房」與「整層住家」這兩種類型的區域，並列出這些區域的名稱。

            //var Q12 = rentDatas.GroupBy(District => District.LocationDistrict)
            //   .Select(data => new
            //   {
            //       area = data.Key,
            //       hasRoom = data.ToList().Exists(type => type.Type == "雅房"),
            //       hasEntireFloor = data.ToList().Exists(type => type.Type == "整層住家")
            //   }).ToList();

            //foreach (var item in Q12)
            //{
            //    if (item.hasRoom == true && item.hasEntireFloor == true)
            //    {
            //        Console.WriteLine($"區域:{item.area} 有同時存在「雅房」與「整層住家」");
            //    }
            //}

            //Q13:統計各樓層區間（1 層、2–6 層、7–12 層、13 層以上）的物件數量與平均租金。

            //var Q13 = rentDatas.GroupBy(x =>
            //{
            //    if (x.Floor == 1)
            //    {
            //        return "1樓";
            //    }
            //    if (x.Floor >= 2 && x.Floor <= 6)
            //    {
            //        return "2-6樓";
            //    }
            //    if (x.Floor >= 7 && x.Floor <= 12)
            //    {
            //        return "7-12樓";
            //    }
            //    return "13樓以上";
            //})
            //    .Select(data => new
            //    {
            //        name = data.Key,
            //        count = data.Count(),
            //        averageRent = data.Average(x => x.Rent)
            //    }).OrderByDescending(x => x.averageRent).ToList();

            //foreach (var item in Q13)
            //{
            //    Console.WriteLine($"{item.name}的物件數量:{item.count} || 平均租金:{item.averageRent}");
            //}


            //困難（14–20）

            //Q14:找出「坪效最差」的前 5 筆物件，定義為每坪租金（Rent ÷ SizePing）最高者，並回傳物件資訊與計算出的每坪租金，四捨五入至整數。

            //var Q14 = rentDatas.Select(x => new
            //{
            //    area = x.LocationDistrict,
            //    type = x.Type,
            //    rentPerPing = (int)Math.Round(x.Rent / x.SizePing, MidpointRounding.AwayFromZero)
            //})
            //    .OrderByDescending(x => x.rentPerPing)
            //    .Take(5)
            //    .ToList();

            //foreach (var item in Q14)
            //{
            //    Console.WriteLine($"區域:{item.area}  || 類型:{item.type} || 每坪租金:{item.rentPerPing}");
            //}

            //Q15:以行政區分組後，找出各區內租金的「中位數」，並依中位數由高到低排列。

            //var Q15 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        midPrice = data.Median(z => z.Rent),
            //    }).OrderByDescending(x => x.midPrice).ToList();

            //foreach (var item in Q15)
            //{
            //    Console.WriteLine($"區域:{item.area} || 中位數租金:{item.midPrice}");
            //}


            //Q16:對全部 200 筆資料做以下分析：先依行政區分組，再在每個區內依物件類型二次分組，最終輸出一個三層結構：區域 → 類型 → 該類型下所有物件的租金清單（由低到高排序）。

            //var Q16 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Select(x => new
            //    {
            //        area = x.Key,
            //        type = x.GroupBy(y => y.Type)
            //        .Select(data => new
            //        {
            //            type = data.Key,
            //            data = data.OrderBy(rent => rent.Rent).ToList()
            //        }).ToList()
            //    }).ToList();


            //foreach (var area in Q16)
            //{
            //    Console.WriteLine($"區域:{area.area}");
            //    foreach (var type in area.type)
            //    {
            //        Console.WriteLine($"類型:{type.type}");
            //        foreach (var data in type.data)
            //        {
            //            Console.WriteLine($"租金:{data.Rent}");
            //        }
            //        Console.WriteLine("\n");
            //    }
            //}

            //Q17:找出「性價比最高」的行政區，定義為：（區內具備完整設備物件比例 × 100）÷ 區內平均租金 的值最大者，完整設備定義同第 8 題。

            //var Q17 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        averageRent = data.Average(x => x.Rent),
            //        hasfullApplianceCount = data.ToList().FindAll(x => x.HasAC == true && x.HasWasher == true && x.HasFridge == true && x.HasWaterHeater == true && x.HasGas == true && x.HasInternet == true).Count()
            //    }).OrderByDescending(x => ((double)x.hasfullApplianceCount * 100) / x.averageRent).ToList();

            //foreach (var item in Q17)
            //{
            //    Console.WriteLine($"區域:{item.area}  || 性價比值:{item.hasfullApplianceCount * 100 / item.averageRent} ||區內平均租金:{item.averageRent} || 區內具備完整物件數:{item.hasfullApplianceCount}");
            //}


            //Q18:假設你有一份「理想條件清單」：近捷運、可養寵物、有電梯、有陽台、租金 ≤ 25,000。請使用 Aggregate 對每筆物件計算一個「符合分數」（每符合一項得 1 分），並回傳分數最高的前 5 筆物件及其得分。

            //List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //int sum = nums.Aggregate(0, (total, next) =>
            //{
            //    if (next % 2 == 1)
            //        return total + next;
            //    return total + (next * 2);
            //});

            //List<string> result = rentDatas.Aggregate(new List<string>(), (datas, next) =>
            //{
            //    string area = next.LocationDistrict;
            //    string type = next.Type;
            //    int rent = next.Rent;
            //    int count = 0;
            //    if (next.HasAC == true)
            //    {
            //        count++;
            //    }
            //    if (next.AllowsPets == true)
            //    {
            //        count++;
            //    }
            //    if (next.HasElevator == true)
            //    {
            //        count++;
            //    }
            //    if (next.HasBalcony == true)
            //    {
            //        count++;
            //    }
            //    if (next.Rent <= 25000)
            //    {
            //        count++;
            //    }
            //    datas.Add($"分數:{count} || 區域:{area} || 類型:{type} || 租金:{rent}");
            //    return datas;
            //}).OrderByDescending(x => x).ToList();

            //foreach (string area in result)
            //{
            //    Console.WriteLine(area);
            //}





            //Q19:找出所有「跨區重複模式」：定義為在不同行政區中，同時滿足「相同類型、相同樓層區間（定義同第 13 題）、租金差距在 2,000 元以內」的物件配對，列出所有這樣的配對（區域A、區域B、類型、租金A、租金B）。

            //var Q19 = rentDatas.GroupBy(x =>
            //{
            //    if (x.Floor == 1)
            //    {
            //        return $"{x.Type}:1樓";
            //    }
            //    if (x.Floor >= 2 && x.Floor <= 6)
            //    {
            //        return $"{x.Type}:2-6樓";
            //    }
            //    if (x.Floor >= 7 && x.Floor <= 12)
            //    {
            //        return $"{x.Type}:7-12樓";
            //    }
            //    return $"{x.Type}:13樓以上";
            //}).Where(z => z.Count() > 1)
            //.SelectMany(data => data.SelectMany((next, index) => data.Skip(index + 1)
            //.Where(current => current.LocationDistrict != next.LocationDistrict && Math.Abs(current.Rent - next.Rent) <= 2000)
            //.Select(newdata => new
            //{
            //    areaA = newdata.LocationDistrict,
            //    areaB = next.LocationDistrict,
            //    floorA = newdata.Floor,
            //    floorB = next.Floor,
            //    rentA = newdata.Rent,
            //    rentB = next.Rent,
            //    type = data.Key
            //})
            //.ToList()));

            //foreach (var data in Q19)
            //{
            //    Console.WriteLine($"區域A:{data.areaA} || 租金A:{data.rentA} || 樓層A:{data.floorA}樓 || 類型:{data.type} || 區域B:{data.areaB} || 租金B:{data.rentB} || 樓層B:{data.floorB}樓 ");
            //}


            //Q20:使用 SelectMany 將每筆物件「展開」成多筆特徵記錄，規則為：將每個值為 true 的 bool 欄位（HasAC、HasWasher、HasFridge 等共 9 個）各自展開為一筆 { 區域, 類型, 特徵名稱 }
            //的記錄；最後統計各特徵在全部 200 筆中出現的次數與出現比例（%），依出現次數降序排列。


            //var Q20 = rentDatas.SelectMany(x =>
            //{
            //    return x.GetType().GetProperties().Where(y => y.Name.StartsWith("Has") && (bool)y.GetValue(x));
            //})
            //.GroupBy(x => x.Name)
            //.Select(x => new
            //{
            //    Count = x.Count(),
            //    Rate = (double)x.Count() / rentDatas.Count(),
            //    x.Key
            //})
            //    .ToList();

            //foreach (var data in Q20)
            //{
            //    Console.WriteLine($"{data.Key}, {data.Count} , {data.Rate.ToString("P")}");
            //}

            //中等（1–4）

            //Q21:找出每個行政區中，「坪數最大」與「坪數最小」的物件各一筆，回傳區域、類型、坪數與租金，並在同一個查詢中一併計算該區的坪數全距（最大坪數 - 最小坪數）。

            //var Q21 = rentDatas.GroupBy(District => District.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        maxping = data.OrderByDescending(x => x.SizePing).Take(1).First(),
            //        minping = data.OrderBy(x => x.SizePing).Take(1).First(),
            //        diff = data.Max(x => x.SizePing) - data.Min(x => x.SizePing),
            //    })
            //    .ToList();

            //foreach (var data in Q21)
            //{
            //    Console.WriteLine($"區域:{data.area}");
            //    Console.WriteLine($"坪數最大:  類型:{data.maxping.Type} || 坪數:{data.maxping.SizePing} || 租金:{data.maxping.Rent}");
            //    Console.WriteLine($"坪數最小:  類型:{data.minping.Type} || 坪數:{data.minping.SizePing} || 租金:{data.minping.Rent}");
            //    Console.WriteLine($"坪數全距:{data.diff}");
            //    Console.WriteLine("\n");
            //}



            //Q22:將所有物件依「每坪租金」分成四個等級：低（< 800）、中（800–1200）、高（1200–1800）、極高（> 1800），統計每個等級的物件數量與各等級中最常見的行政區。

            //var Q22 = rentDatas.GroupBy(x =>
            //{
            //    var rentPerPing = x.Rent / x.SizePing;
            //    if (rentPerPing < 800)
            //    {
            //        return "低（< 800）";
            //    }
            //    else if (rentPerPing >= 800 && rentPerPing < 1200)
            //    {
            //        return "中（800–1200）";
            //    }
            //    else if (rentPerPing >= 1200 && rentPerPing < 1800)
            //    {
            //        return "高（1200–1800）";
            //    }
            //    else
            //    {
            //        return "極高（> 1800）";
            //    }
            //})
            //    .Select(data => new
            //    {
            //        level = data.Key,
            //        count = data.Count(),
            //        area = data.GroupBy(x => x.LocationDistrict)
            //        .Select(item => new
            //        {
            //            district = item.Key,
            //            sameCount = item.Count(),
            //        })
            //        .OrderByDescending(max => max.sameCount)
            //        .Take(1)
            //        .First()
            //    }).ToList();

            //foreach (var item in Q22)
            //{
            //    Console.WriteLine($"等級:{item.level} || 物件數量:{item.count} || 常見的區域:{item.area.district} || 數量:{item.area.sameCount}");
            //}


            //Q23:找出所有「樓層比例偏高」的物件，定義為該物件樓層 ÷ 總樓層數 ≥ 0.7，統計這些物件在各行政區的數量，並計算其占該區總物件數的百分比。

            //var Q23 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Select(data => new
            //    {
            //        area = data.Key,
            //        count = data.Count(),
            //        HighFloorCount = data.ToList().Where(x => ((double)x.Floor / x.TotalFloors) >= 0.7).Count(),
            //        HighFloorRate = ((double)data.ToList().Where(x => ((double)x.Floor / x.TotalFloors) >= 0.7).Count() / data.Count()).ToString("P"),
            //    }).ToList();

            //foreach (var data in Q23)
            //{
            //    Console.WriteLine($"區域:{data.area} || 物件數量:{data.count} || 樓層比例偏高物件數量:{data.HighFloorCount} || 占該區總物件數的百分比:{data.HighFloorRate}");
            //}

            //Q24:使用 Join 將兩批資料（前 100 筆與後 100 筆）以「行政區 + 類型」為鍵做內部連接，找出兩批中同區同類型的物件組合，並計算每個組合的跨批次平均租金差。

            //var front = rentDatas.Take(103).ToList();
            //var back = rentDatas.Skip(103).ToList();

            //var Q24 = front.Join(
            //    back,
            //    keyA => new { keyA.LocationDistrict, keyA.Type },
            //    keyB => new { keyB.LocationDistrict, keyB.Type },
            //    (keyA, keyB) => new
            //    {
            //        area = keyA.LocationDistrict,
            //        type = keyB.Type,
            //        rentA = keyA.Rent,
            //        rentB = keyB.Rent
            //    })
            //    .GroupBy(x => new { x.area, x.type })
            //    .Select(z => new
            //    {
            //        z.Key.area,
            //        z.Key.type,
            //        avg = z.Average(x => Math.Abs(x.rentA - x.rentB))
            //    }).ToList();

            //foreach (var data in Q24)
            //{
            //    Console.WriteLine($"{data.area} || {data.type} || {data.avg}");
            //}


            //困難（5–10）
            //Q25:對全部 200 筆做「滑動視窗分析」：將資料依租金排序後，用 Zip 或 Skip/ Take 實作每 10 筆為一個視窗（共 20 個視窗），計算每個視窗內的平均租金、最高與最低租金，最後找出「視窗內租金標準差最大」的那個視窗。

            //var Q25 = rentDatas.OrderByDescending(x => x.Rent)
            //   .Select((data, index) =>
            //   {
            //       double avgRent = rentDatas.Skip(index).Take(10).Average(x => x.Rent);
            //       int maxRent = rentDatas.Skip(index).Take(10).Max(x => x.Rent);
            //       int minRent = rentDatas.Skip(index).Take(10).Min(x => x.Rent);
            //       double sumOfSquares = rentDatas.Skip(index).Take(10).Sum(x => Math.Pow(x.Rent - avgRent, 2));
            //       double standardRent = Math.Sqrt((double)sumOfSquares / 10);

            //       return new
            //       {
            //           sumOfSquares,
            //           standardRent
            //       };
            //   }).Max(x => x.standardRent);

            //Q26:找出每個行政區中，設備數量（9 個 bool 欄位中值為 true 的總數）「高於該區平均設備數」的物件，並統計這些物件的租金是否也同步高於該區平均租金，回傳各區的「設備與租金正相關物件比例」。

            //var Q26 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Select((data, index) =>
            //    {
            //        string area = data.Key;
            //        double avgRent = data.ToList().Average(x => x.Rent);
            //        int datacount = data.Count();

            //        var datalist = data.ToList().Select(x =>
            //        {
            //            int applianceCount = x.GetType().GetProperties().Where(y => y.Name.StartsWith("Has") && (bool)y.GetValue(x) == true).Count();
            //            int rent = x.Rent;
            //            return new
            //            {
            //                applianceCount,
            //                rent
            //            };
            //        }).ToList();

            //        int totalApplianceCount = data.ToList().Select(x =>
            //        {
            //            int count = x.GetType().GetProperties().Where(y => y.Name.StartsWith("Has") && (bool)y.GetValue(x) == true).Count();
            //            return new { count };
            //        }).Sum(x => x.count);

            //        var resultlist = datalist.Where(x => x.applianceCount > (double)totalApplianceCount / datacount && x.rent > avgRent).ToList();
            //        double result = ((double)resultlist.Count / datacount);
            //        return new
            //        {
            //            area,
            //            result
            //        };
            //    }).ToList();

            //foreach (var item in Q26)
            //{
            //    Console.WriteLine($"區域:{item.area} || 相關比例:{item.result.ToString("P")}");
            //}


            //Q27:使用 Aggregate 對全部 200 筆資料建立一個「區域租金分布報告」，輸出為 Dictionary<string, (int Min, int Max, double Avg, int Median)>，其中 key 為行政區名稱，value 為該區的最低、最高、平均、中位數租金，整個過程只能使用一次 Aggregate 完成（不能在外部再做 LINQ 查詢）。

            //var Q27 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Aggregate(new Dictionary<string, (int Min, int Max, double Avg, int Median)>(), (datas, next) =>
            //{
            //    if (!datas.ContainsKey(next.Key))
            //    {
            //        datas.Add(next.Key, (next.ToList().Min(x => x.Rent), next.ToList().Max(x => x.Rent), next.ToList().Average(x => x.Rent), (int)next.ToList().Median(x => x.Rent)));
            //    }
            //    return datas;
            //});

            //Q28:找出「設備互補配對」：定義為兩筆物件合併後能湊齊所有 9 項設備（即兩筆的設備聯集 = 全部 9 項），且兩筆必須位於相同行政區、相同類型，列出所有這樣的配對及兩筆的租金總和，依租金總和升序排列。



            //var Q28 = rentDatas.GroupBy(x => new { x.LocationDistrict, x.Type })
            //    .Where(x => x.Count() >= 2)
            //    .Select(x => x.SelectMany((y, index) => x.Skip(index + 1).Select(z =>
            //    {
            //        string areaA = y.LocationDistrict;
            //        string areaB = z.LocationDistrict;
            //        string typeA = y.Type;
            //        string typeB = z.Type;
            //        int rentA = y.Rent;
            //        int rentB = z.Rent;
            //        y.HasWaterHeater = true;
            //        y.HasInternet = false;
            //        y.HasWasher = true;
            //        y.HasParking = false;
            //        y.HasFridge = true;
            //        y.HasBalcony = false;
            //        y.HasBed = true;
            //        y.HasGas = false;
            //        y.HasAC = true;
            //        y.HasElevator = false;

            //        z.HasWaterHeater = false;
            //        z.HasInternet = true;
            //        z.HasWasher = false;
            //        z.HasParking = true;
            //        z.HasFridge = false;
            //        z.HasBalcony = true;
            //        z.HasBed = false;
            //        z.HasGas = true;
            //        z.HasAC = false;
            //        z.HasElevator = true;
            //        var dataA = y.GetType().GetProperties().Where(g => g.Name.StartsWith("Has")).ToList();
            //        var dataB = z.GetType().GetProperties().Where(g => g.Name.StartsWith("Has")).ToList();

            //        var result = dataA.Select((data, i) =>
            //        {
            //            if ((bool)data.GetValue(y) == true || (bool)data.GetValue(z) == true)
            //            {
            //                return true;
            //            }
            //            return false;
            //        }).ToList();
            //        bool isbool = !result.Contains(false);
            //        return new { areaA, typeA, rentA, dataA, areaB, typeB, rentB, dataB, isbool };
            //    })).Where(u => u.isbool).ToList()).ToList();


            //Q29:使用 GroupBy +SelectMany + Zip 實作以下分析：在每個行政區內，將物件依租金排序後，用 Zip 將「排名奇數位」與「排名偶數位」的物件配對，計算每一對的租金差，最後找出所有區中「配對租金差平均值」最大的區域。


            //var Q29 = rentDatas.GroupBy(x => x.LocationDistrict)
            //   .Select(x =>
            //   {
            //       var area = x.OrderByDescending(y => y.LocationDistrict);
            //       var avg = area.SelectMany((y, index) => x.Skip(index).Take(1).Zip(x.Skip(index + 1).Take(1), (first, second) =>
            //        {
            //            int count = x.Count();
            //            int firstnum = first.Rent;
            //            int secnum = second.Rent;
            //            int diff = first.Rent - second.Rent;
            //            return new { area, diff, firstnum, secnum, count };
            //        })).Average(y => y.diff);

            //       return new { avg, x.Key };
            //   }).ToList();

            //foreach (var item in Q29)
            //{
            //    Console.WriteLine($"區域:{item.Key} || 平均租金差:{item.avg}");
            //}



            //Q30:實作一個「租金異常偵測」：對每個行政區，計算該區的平均租金與標準差，找出租金超出「平均 ± 1.5 個標準差」範圍的物件，標記為異常，回傳這些物件的區域、類型、租金、該區平均租金，以及該物件偏離平均的幅度（以標準差倍數表示，保留兩位小數）。
            //σ = √( Σ(每筆租金 - 平均租金)² / N )

            //var Q30 = rentDatas.GroupBy(x => x.LocationDistrict)
            //    .Select(x => x.Select((y, index) =>
            //    {
            //        string area = x.Key;
            //        string type = y.Type;
            //        double rent = (double)y.Rent;
            //        double avgRent = x.Average(z => z.Rent);
            //        double sumOfSquares = x.Sum(z => Math.Pow(z.Rent - avgRent, 2));
            //        double standardRent = Math.Sqrt((double)sumOfSquares / x.Count());

            //        double threshold = 1.5;
            //        double lowerBound = avgRent - (standardRent * threshold);
            //        double upperBound = avgRent + (standardRent * threshold);
            //        bool isbool = rent < lowerBound || upperBound < rent ? true : false;
            //        decimal result = Math.Round((decimal)(rent - avgRent) / (int)standardRent, 2);
            //        return new { area, type, rent, avgRent, sumOfSquares, standardRent, isbool, result };
            //    }).Where(z => z.isbool == true).ToList());

            //foreach (var data in Q30)
            //{
            //    foreach (var item in data)
            //    {
            //        Console.WriteLine($"區域:{item.area} || 類型:{item.type} || 租金:{item.rent} || 該區平均租金:{item.avgRent} || 偏離平均的幅度:{item.result}");
            //    }
            //}


            Console.ReadLine();
            Console.ReadKey();

            //.SelectMany(data => data.SelectMany((next, index) => data.Skip(index + 1)
            //.Where(current => current.LocationDistrict != next.LocationDistrict && Math.Abs(current.Rent - next.Rent) <= 2000)
            //.Select(newdata => new
        }
    }
}
