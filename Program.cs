using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("__________----------CLASS WORK:-----------__________");

Console.WriteLine("__________Products that cost more than $1,000,000:__________");      
var expensive = Data.Products.Where(p => p.Price > 1_000_000);
foreach (var p in expensive)
    Console.WriteLine($"{p.Name} - {p.Price}");

Console.WriteLine("__________Active products:__________");
var active = Data.Products.Where(p => p.IsActive);
foreach (var p in active)
    Console.WriteLine($"{p.Name} - {p.Price}"); 

Console.WriteLine("__________BIR CATEGORY:__________");
var category = Data.Products.Where(p => p.Category == "Texnika");
foreach (var p in category)
    Console.WriteLine($"{p.Name} - {p.Price}"); 

Console.WriteLine("__________Brand products Name:__________"); 
var techNames = Data.Products
    .Where(p => p.Category == "Texnika")
    .Select(p => p.Name);
foreach (var name in techNames)
    Console.WriteLine(name);   

Console.WriteLine("__________Very cheap products:__________");
var cheapest5 = Data.Products.OrderBy(p => p.Price).Take(5);
foreach (var p in cheapest5)
    Console.WriteLine($"{p.Name} - {p.Price}");

Console.WriteLine("__________Most expensive products:__________");
var top10 = Data.Products.OrderByDescending(p => p.Price).Take(10);
foreach (var p in top10)
    Console.WriteLine($"{p.Name} - {p.Price}");

Console.WriteLine("__________Highest than middle rating products:__________");
var topRated = Data.Products.Where(p => p.Rating > 3.5);
foreach (var p in topRated)
    Console.WriteLine($"{p.Name} - {p.Price} - {p.Rating}");

Console.WriteLine("__________Products not in stock:__________");
var outOfStock = Data.Products.Where(p => p.Stock == 0);
foreach (var p in outOfStock)
    Console.WriteLine($"{p.Name} - {p.Price} - {p.Stock}");

Console.WriteLine("__________List of the categories:__________");
var catergories = Data.Products.Select(p => p.Category).Distinct();
foreach (var c in catergories)
    Console.WriteLine(c);

Console.WriteLine("__________Group products by category:");
var grouped = Data.Products.GroupBy(p => p.Category);
foreach (var group in grouped)
Console.WriteLine($"{group.Key} - {group.Count()} products");

Console.WriteLine("__________The middle price of all products:__________");
var averagePrice = Data.Products.Average(p => p.Price);
Console.WriteLine($"Average price: {averagePrice}");

Console.WriteLine("__________Average price by category:__________");
var avgPrices = Data.Products.GroupBy(p => p.Category)
    .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.Price) });
foreach (var item in avgPrices)
    Console.WriteLine($"{item.Category}: {item.AvgPrice:F2}");

Console.WriteLine("__________Dictionary:_________");
var storageValues = Data.Products.ToDictionary(p => p.Name, p => p.Price);
foreach (var kvp in storageValues)
   Console.WriteLine($"{kvp.Key} - {kvp.Value}");


Console.WriteLine("__________Saving products to a file:__________");
var storageFiles = Data.Products.Select(p => $"{p.Name},{p.Price},{p.Category},{p.IsActive},{p.Stock},{p.Rating}");
foreach (var line in storageFiles)
    Console.WriteLine(line);

    var totalvalue = Data.Products.Sum(p => p.Price);
    Console.WriteLine($"        Total value of all products: {totalvalue}");

Console.WriteLine("__________Top 3 brand products by rating:__________");
var topBrandProducts = Data.Products
    .GroupBy(p => p.Brand)
    .Select(g => new { Brand = g.Key, Count = g.Count() })
    .OrderByDescending(s => s.Count)
    .Take(3);
    foreach (var b in topBrandProducts)
    Console.WriteLine($"{b.Brand} - {b.Count} products");
    
Console.WriteLine("__________KOMPLEKS SO‘ROV:__________");
var result = Data.Products
    .Where(p => p.IsActive)
    .Where(p => p.Price >= 200_000 && p.Price <= 5_000_000)
    .Where(p => p.Stock > 0)
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.Price)
    .Select(p => new { p.Name, p.Category, p.Price });
foreach (var item in result)
    Console.WriteLine($"{item.Name} | {item.Category} | {item.Price}");



Console.WriteLine("__________----------UYGA VAZIFA:-----------__________");

var products = Data.Products;

var lowStock = products
    .Where(p => p.IsActive && p.Stock <= 5 && p.Stock != 0)
    .OrderBy(p => p.Stock)
    .Select(p => new { p.Name, p.Stock, p.Rating });

foreach (var item in lowStock)
    Console.WriteLine($"{item.Name} | Zaxira: {item.Stock} | Reyting: {item.Rating}");

Console.WriteLine("__________Category and Brand filter:__________");
var categories = new[] { "Telefon" , "Texnika" };
var brand = new[] { "Samsung", "Sony" };

var filter = products
    .Where(p => p.IsActive
             && categories.Contains(p.Category)
             && brand.Contains(p.Brand))
    .OrderByDescending(p => p.Price)
    .Select(p => new { p.Name, p.Category, p.Brand, p.Price });

foreach (var item in filter)
    Console.WriteLine($"{item.Name} | {item.Brand} | {item.Price}");

Console.WriteLine("__________The most two expensive product in each category:__________");

var top2PerCategory = products
    .GroupBy(p => p.Category)
    .OrderBy(g => g.Key)
    .SelectMany(g => g
        .OrderByDescending(p => p.Price)
        .Take(2)
        .Select(p => new { Category = g.Key, p.Name, p.Price }));

foreach (var item in top2PerCategory)
    Console.WriteLine($"{item.Category} | {item.Name} | {item.Price}");

Console.WriteLine("__________Brand rating report:__________");

var brandRating = products
    .GroupBy(p => p.Brand)
    .Select(g => new
    {
        Brand = g.Key,
        ProductCount = g.Count(),
        AvgRating = g.Average(p => p.Rating),
        MaxRating = g.Max(p => p.Rating)
    })
    .Where(x => x.AvgRating >= 4.5)
    .OrderByDescending(x => x.AvgRating);

foreach (var item in brandRating)
    Console.WriteLine($"{item.Brand} | Soni: {item.ProductCount} | O'rtacha: {item.AvgRating:F2} | Eng yaxshi: {item.MaxRating}");

    
Console.WriteLine("_________Expensive than 10000000:_________");
var brandStock = products
    .GroupBy(p => p.Brand)
    .Select(g => new
    {
        Brand = g.Key,
        TotalStockValue = g.Sum(p => p.Price * p.Stock),
        ProductCount = g.Count()
    })
    .Where(x => x.TotalStockValue > 1_000_000)
    .OrderByDescending(x => x.TotalStockValue);

foreach (var item in brandStock)
    Console.WriteLine($"{item.Brand} | Jami qiymat: {item.TotalStockValue} | Soni: {item.ProductCount}");


Console.WriteLine(" ____________LIST OF NAMES USING PAGINATION_____________");

int pagesSize = 10 ;
int PageNumber = 2;

var page = products
    .OrderBy(p => p.Brand)
    .ThenBy(p => p.Name)
    .Skip((PageNumber - 1) * pagesSize)
    .Take(pagesSize)
    .Select(p => new { p.Brand, p.Name });

foreach (var item in page)
    Console.WriteLine($"{item.Brand} | {item.Name}");

