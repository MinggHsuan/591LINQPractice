using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _591Practice
{
    internal class TaipeiRentalSeedData
    {
        // TaipeiRentalSeedData.cs
        // 206 筆台北市租屋假資料（依真實行情設定租金）


        public static List<RentalListing> GetListings() => new List<RentalListing>
    {
        // ── 大安區（高租金，13,000–55,000） ──────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 52000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 38.5, Floor = 8, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "獨立套房", Rent = 18000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 12.0, Floor = 5, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "分租套房", Rent = 13500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 45000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 32.0, Floor = 11, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "雅房", Rent = 8500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.0, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 38000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 7, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "獨立套房", Rent = 22000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 15.0, Floor = 10, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },

        // ── 信義區（高租金，12,000–60,000） ──────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 58000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 45.0, Floor = 20, TotalFloors = 30,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "獨立套房", Rent = 20000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 13.5, Floor = 6, TotalFloors = 16,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "分租套房", Rent = 14000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.0, Floor = 4, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 42000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 30.0, Floor = 14, TotalFloors = 22,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "雅房", Rent = 9000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },

        // ── 松山區（中高租金，10,000–40,000） ────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 38000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 9, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "獨立套房", Rent = 16000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.0, Floor = 4, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "分租套房", Rent = 11000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 28000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 22.0, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "雅房", Rent = 7500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 1, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },

        // ── 中山區（中高租金，9,000–38,000） ─────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 35000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 27.0, Floor = 10, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "獨立套房", Rent = 15000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 10.5, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "分租套房", Rent = 10000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.0, Floor = 3, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 25000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 20.5, Floor = 5, TotalFloors = 11,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "雅房", Rent = 7000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 32000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 24.0, Floor = 8, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },

        // ── 中正區（中租金，8,500–35,000） ───────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 33000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 25.0, Floor = 9, TotalFloors = 13,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "獨立套房", Rent = 14000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 10.0, Floor = 6, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "分租套房", Rent = 9500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.0, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "雅房", Rent = 7000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 2, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 22000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 18.0, Floor = 4, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },

        // ── 萬華區（偏低租金，6,000–22,000） ─────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 20000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 25.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "獨立套房", Rent = 10000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.0, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "分租套房", Rent = 7500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.0, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "雅房", Rent = 6000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 4.5, Floor = 3, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 16000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 20.0, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },

        // ── 大同區（偏低租金，6,500–22,000） ─────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "整層住家", Rent = 21000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 23.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "獨立套房", Rent = 10500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "分租套房", Rent = 7800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.0, Floor = 1, TotalFloors = 3,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "雅房", Rent = 6500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 4.5, Floor = 4, TotalFloors = 5,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },

        // ── 士林區（中租金，7,500–32,000） ───────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 30000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "獨立套房", Rent = 13000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 10.0, Floor = 5, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "分租套房", Rent = 9000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.0, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "雅房", Rent = 7500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 20000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 19.0, Floor = 6, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 26000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "透天厝", SizePing = 35.0, Floor = 2, TotalFloors = 3,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = false, HasBalcony = true
        },

        // ── 內湖區（中租金，8,000–35,000） ───────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 32000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 30.0, Floor = 10, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "獨立套房", Rent = 14000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.5, Floor = 7, TotalFloors = 14,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "分租套房", Rent = 9500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "雅房", Rent = 8000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 22000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 20.0, Floor = 5, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 28000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },

        // ── 北投區（中低租金，7,000–28,000） ─────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 26000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "獨立套房", Rent = 11500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.5, Floor = 3, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "分租套房", Rent = 8000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "雅房", Rent = 7000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 3, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 19000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = true, ShortTermRent = false,
            BuildingType = "透天厝", SizePing = 32.0, Floor = 1, TotalFloors = 3,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = false, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 22000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 25.0, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },

        // ── 文山區（中低租金，7,000–28,000） ─────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 25000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "獨立套房", Rent = 11000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.0, Floor = 4, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "分租套房", Rent = 8000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "雅房", Rent = 7000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 4.5, Floor = 3, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 18000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 18.5, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 21000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "透天厝", SizePing = 30.0, Floor = 2, TotalFloors = 3,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = false, HasBalcony = true
        },

        // ── 南港區（中租金，8,500–30,000） ───────────────────────────────────
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 28000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 27.0, Floor = 9, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "獨立套房", Rent = 13500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.0, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "分租套房", Rent = 9000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "雅房", Rent = 8500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 20000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 19.0, Floor = 4, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },

        // ── 補充：各區進階物件，湊至100筆 ────────────────────────────────────
        new RentalListing // 61
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 60000, Rooms = 4, Bathrooms = 3,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 50.0, Floor = 18, TotalFloors = 25,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 62
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 65000, Rooms = 4, Bathrooms = 3,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 55.0, Floor = 25, TotalFloors = 35,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 63
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 40000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 38.0, Floor = 12, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 64
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "獨立套房", Rent = 18000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 14.0, Floor = 9, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 65
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 36000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 33.0, Floor = 11, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 66
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 24000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 22.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 67
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 17000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 22.0, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 68
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "獨立套房", Rent = 12000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 10.0, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 69
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 24000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 21.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 70
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 28000, Rooms = 2, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 24.0, Floor = 11, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 71
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 55000, Rooms = 4, Bathrooms = 3,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "別墅", SizePing = 60.0, Floor = 1, TotalFloors = 3,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = false, HasBalcony = true
        },
        new RentalListing // 72
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "獨立套房", Rent = 24000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 16.0, Floor = 14, TotalFloors = 22,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 73
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 33000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 29.0, Floor = 10, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 74
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 30000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 9, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 75
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 23000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 6, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 76
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "整層住家", Rent = 24000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 25.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 77
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "獨立套房", Rent = 14500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 78
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "獨立套房", Rent = 15500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 12.0, Floor = 4, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 79
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 15000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 20.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 80
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 19000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 21.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 81
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "獨立套房", Rent = 12000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 82
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 48000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 36.0, Floor = 13, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 83
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 50000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 40.0, Floor = 22, TotalFloors = 30,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 84
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "獨立套房", Rent = 13000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 85
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 17500, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 20.0, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 86
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "獨立套房", Rent = 11000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 87
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 34000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 35.0, Floor = 12, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 88
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 30000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 7, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 89
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "分租套房", Rent = 8500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 90
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "獨立套房", Rent = 12500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 10.0, Floor = 4, TotalFloors = 8,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 91
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 42000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 38.0, Floor = 15, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 92
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 35000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 32.0, Floor = 13, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 93
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "分租套房", Rent = 14500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.0, Floor = 3, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 94
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "分租套房", Rent = 15000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 9.5, Floor = 5, TotalFloors = 14,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 95
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 30000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 27.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 96
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "獨立套房", Rent = 11500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 9.0, Floor = 4, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 97
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "整層住家", Rent = 26000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 27.0, Floor = 9, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 98
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "分租套房", Rent = 9500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 99
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "分租套房", Rent = 9800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 100
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "雅房", Rent = 8000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 2, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        // ── 大安區 ────────────────────────────────────────────────────────────
        new RentalListing // 1
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 43000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 33.0, Floor = 6, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 2
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "獨立套房", Rent = 19500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 13.0, Floor = 9, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 3
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "分租套房", Rent = 14000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.0, Floor = 4, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 4
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "雅房", Rent = 9000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.0, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 5
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 56000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 48.0, Floor = 15, TotalFloors = 22,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 6
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 36000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 25.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 7
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "獨立套房", Rent = 21000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 14.5, Floor = 11, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 8
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 62000, Rooms = 4, Bathrooms = 3,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "別墅", SizePing = 65.0, Floor = 1, TotalFloors = 3,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = false, HasBalcony = true
        },
 
        // ── 信義區 ────────────────────────────────────────────────────────────
        new RentalListing // 9
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 55000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 42.0, Floor = 18, TotalFloors = 28,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 10
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "獨立套房", Rent = 22000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 15.0, Floor = 8, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 11
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "分租套房", Rent = 15500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 10.0, Floor = 6, TotalFloors = 15,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 12
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "雅房", Rent = 9500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 13
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 46000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 36.0, Floor = 12, TotalFloors = 24,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 14
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 70000, Rooms = 4, Bathrooms = 3,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 60.0, Floor = 30, TotalFloors = 40,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
 
        // ── 松山區 ────────────────────────────────────────────────────────────
        new RentalListing // 15
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 36000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 30.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 16
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "獨立套房", Rent = 17000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 12.5, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 17
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "分租套房", Rent = 12000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.0, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 18
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "雅房", Rent = 8000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 19
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 25000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 21.0, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 20
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 44000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 40.0, Floor = 16, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
 
        // ── 中山區 ────────────────────────────────────────────────────────────
        new RentalListing // 21
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 38000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 31.0, Floor = 11, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 22
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "獨立套房", Rent = 16500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.5, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 23
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "分租套房", Rent = 11500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 24
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "雅房", Rent = 7500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 4, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 25
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 27000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 22.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
 
        // ── 中正區 ────────────────────────────────────────────────────────────
        new RentalListing // 26
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 32000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 10, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 27
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "獨立套房", Rent = 15000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.0, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 28
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "分租套房", Rent = 10500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 29
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "雅房", Rent = 7500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 3, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 30
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 24000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 20.0, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
 
        // ── 萬華區 ────────────────────────────────────────────────────────────
        new RentalListing // 31
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 18000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 22.0, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 32
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "獨立套房", Rent = 10800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.5, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 33
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "分租套房", Rent = 7800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.0, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 34
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "雅房", Rent = 6200, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 4.5, Floor = 4, TotalFloors = 5,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 35
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 22000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
 
        // ── 大同區 ────────────────────────────────────────────────────────────
        new RentalListing // 36
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "整層住家", Rent = 20000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 22.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 37
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "獨立套房", Rent = 11000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.5, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 38
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "分租套房", Rent = 8200, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 39
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "雅房", Rent = 6800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 4.5, Floor = 1, TotalFloors = 3,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 40
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "整層住家", Rent = 28000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
 
        // ── 士林區 ────────────────────────────────────────────────────────────
        new RentalListing // 41
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 28000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 27.0, Floor = 7, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 42
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "獨立套房", Rent = 13500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 10.5, Floor = 3, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 43
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "分租套房", Rent = 9500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.0, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 44
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "雅房", Rent = 7800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 45
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 22000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 20.0, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 46
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 36000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 38.0, Floor = 14, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
 
        // ── 內湖區 ────────────────────────────────────────────────────────────
        new RentalListing // 47
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 34000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 31.0, Floor = 9, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 48
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "獨立套房", Rent = 15000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.5, Floor = 5, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 49
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "分租套房", Rent = 10000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 50
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "雅房", Rent = 8500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 3, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 51
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 24000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 21.0, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 52
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 40000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 42.0, Floor = 13, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
 
        // ── 北投區 ────────────────────────────────────────────────────────────
        new RentalListing // 53
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 23000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 26.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 54
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "獨立套房", Rent = 12000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 55
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "分租套房", Rent = 8500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 3, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 56
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "雅房", Rent = 7200, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 2, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 57
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 20000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 21.0, Floor = 4, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 58
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 30000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "透天厝", SizePing = 45.0, Floor = 1, TotalFloors = 3,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = false, HasBalcony = true
        },
 
        // ── 文山區 ────────────────────────────────────────────────────────────
        new RentalListing // 59
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 22000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 24.0, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 60
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "獨立套房", Rent = 11500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.0, Floor = 3, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 61
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "分租套房", Rent = 8200, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 62
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "雅房", Rent = 7200, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.0, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 63
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 17000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 20.0, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 64
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 27000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 29.0, Floor = 8, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
 
        // ── 南港區 ────────────────────────────────────────────────────────────
        new RentalListing // 65
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 30000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 29.0, Floor = 10, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 66
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "獨立套房", Rent = 14000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 11.0, Floor = 7, TotalFloors = 14,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 67
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "分租套房", Rent = 9500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 68
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "雅房", Rent = 8200, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 3, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 69
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 22000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 20.0, Floor = 5, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 70
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 38000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 40.0, Floor = 15, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
 
        // ── 各區補充（混合物件）────────────────────────────────────────────────
        new RentalListing // 71
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 40000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = false, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 30.0, Floor = 10, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 72
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 48000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 38.0, Floor = 20, TotalFloors = 32,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 73
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "獨立套房", Rent = 18000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 13.5, Floor = 10, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 74
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "分租套房", Rent = 12500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 8.5, Floor = 4, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 75
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "整層住家", Rent = 26000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 22.0, Floor = 7, TotalFloors = 13,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 76
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 32000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 30.0, Floor = 9, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 77
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "獨立套房", Rent = 16000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 12.5, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 78
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 27000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 8, TotalFloors = 14,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 79
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 16000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 18.0, Floor = 2, TotalFloors = 4,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 80
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "整層住家", Rent = 26000, Rooms = 2, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 23.0, Floor = 9, TotalFloors = 15,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 81
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "整層住家", Rent = 24000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 82
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "整層住家", Rent = 23000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 22.0, Floor = 6, TotalFloors = 10,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 83
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "整層住家", Rent = 47000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 35.0, Floor = 14, TotalFloors = 20,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 84
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "獨立套房", Rent = 25000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = true,
            BuildingType = "電梯大樓", SizePing = 17.0, Floor = 16, TotalFloors = 24,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 85
        {
            LocationCity = "台北市", LocationDistrict = "松山區",
            Type = "整層住家", Rent = 30000, Rooms = 2, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 24.0, Floor = 11, TotalFloors = 16,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 86
        {
            LocationCity = "台北市", LocationDistrict = "中山區",
            Type = "整層住家", Rent = 34000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 28.0, Floor = 13, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 87
        {
            LocationCity = "台北市", LocationDistrict = "中正區",
            Type = "分租套房", Rent = 11000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 8.0, Floor = 3, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 88
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "雅房", Rent = 8000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 5.5, Floor = 2, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 89
        {
            LocationCity = "台北市", LocationDistrict = "內湖區",
            Type = "整層住家", Rent = 38000, Rooms = 4, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 40.0, Floor = 12, TotalFloors = 18,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 90
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "分租套房", Rent = 8800, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 6.5, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 91
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "獨立套房", Rent = 12500, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 10.5, Floor = 6, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 92
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "分租套房", Rent = 10000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 7.5, Floor = 4, TotalFloors = 5,
            HasAC = true, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 93
        {
            LocationCity = "台北市", LocationDistrict = "萬華區",
            Type = "獨立套房", Rent = 12000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 9.5, Floor = 5, TotalFloors = 10,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 94
        {
            LocationCity = "台北市", LocationDistrict = "大同區",
            Type = "雅房", Rent = 7000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 4.5, Floor = 3, TotalFloors = 4,
            HasAC = false, HasWasher = false, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = false, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 95
        {
            LocationCity = "台北市", LocationDistrict = "大安區",
            Type = "分租套房", Rent = 15000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 9.5, Floor = 5, TotalFloors = 6,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
        new RentalListing // 96
        {
            LocationCity = "台北市", LocationDistrict = "信義區",
            Type = "整層住家", Rent = 44000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 34.0, Floor = 16, TotalFloors = 26,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = true, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 97
        {
            LocationCity = "台北市", LocationDistrict = "北投區",
            Type = "整層住家", Rent = 25000, Rooms = 3, Bathrooms = 2,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 26.0, Floor = 6, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = true, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 98
        {
            LocationCity = "台北市", LocationDistrict = "文山區",
            Type = "整層住家", Rent = 23000, Rooms = 3, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = false, AllowsPets = true, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 27.0, Floor = 7, TotalFloors = 12,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = true, HasBalcony = true
        },
        new RentalListing // 99
        {
            LocationCity = "台北市", LocationDistrict = "南港區",
            Type = "獨立套房", Rent = 15000, Rooms = 1, Bathrooms = 1,
            IsNearMRT = true, IsNewlyListed = true, AllowsPets = false, ShortTermRent = false,
            BuildingType = "電梯大樓", SizePing = 12.0, Floor = 8, TotalFloors = 16,
            HasAC = true, HasWasher = false, HasFridge = true, HasWaterHeater = true,
            HasGas = false, HasInternet = true, HasBed = true,
            HasParking = false, HasElevator = true, HasBalcony = false
        },
        new RentalListing // 100
        {
            LocationCity = "台北市", LocationDistrict = "士林區",
            Type = "整層住家", Rent = 18000, Rooms = 2, Bathrooms = 1,
            IsNearMRT = false, IsNewlyListed = false, AllowsPets = false, ShortTermRent = false,
            BuildingType = "公寓", SizePing = 20.0, Floor = 1, TotalFloors = 4,
            HasAC = true, HasWasher = true, HasFridge = false, HasWaterHeater = true,
            HasGas = true, HasInternet = true, HasBed = false,
            HasParking = false, HasElevator = false, HasBalcony = false
        },
       };
    }
}
