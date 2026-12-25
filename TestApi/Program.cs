using Service;
using System;
using System.Threading.Tasks;
using Model;

namespace TestApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--password-tests")
            {
                await PasswordApiTests.Run();
            }
            else
            {
                await RunDealershipTests();
            }
        }

        private static async Task RunDealershipTests()
        {
            Console.WriteLine("TestApi Started");
            Console.WriteLine("Press Enter when the server is ready");

            Console.ReadLine();

            try
            {
                RentCarApi rentCarApi = new RentCarApi();

                string test = Guid.NewGuid().ToString("N").Substring(0, 6);

                int number = new Random().Next(10000000, 99999995);

                Console.WriteLine("---------- Role GET ----------");

                RoleList roles = await rentCarApi.GetAllRole();

                for (int index = 0; index < roles.Count; index++)
                {
                    Role r = roles[index];
                    Console.WriteLine(r.Id + " " + r.RoleName);
                }

                Console.WriteLine("Count: " + roles.Count);

                Console.WriteLine("---------- Role INSERT ----------");

                Role myRole = new Role()
                {
                    RoleName = "TestRole" + test
                };

                Console.WriteLine(await rentCarApi.InsertAllRole(myRole));

                roles = await rentCarApi.GetAllRole();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < roles.Count; index++)
                    {
                        Role r = roles[index];
                        if (r.RoleName == "TestRole" + test)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in roles");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in roles");
                    myRole = roles[match];
                }

                Console.WriteLine("Count: " + roles.Count);

                Console.WriteLine("---------- Role UPDATE ----------");

                myRole.RoleName = "UpdatedRole" + test;

                Console.WriteLine(await rentCarApi.UpdateAllRole(myRole));

                roles = await rentCarApi.GetAllRole();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < roles.Count; index++)
                    {
                        Role r = roles[index];
                        if (r.Id == myRole.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in roles");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in roles");
                    myRole = roles[match];
                }

                Console.WriteLine(myRole.RoleName);


                Console.WriteLine("\n---------- Companys GET ----------");

                CompanysList companys = await rentCarApi.GetAllCompanys();

                for (int index = 0; index < companys.Count; index++)
                {
                    Companys c = companys[index];
                    Console.WriteLine(c.Id + " " + c.CompanyName);
                }

                Console.WriteLine("Count: " + companys.Count);

                Console.WriteLine("---------- Companys INSERT ----------");

                Companys myCompany = new Companys()
                {
                    CompanyName = "TestCompany" + test
                };

                Console.WriteLine(await rentCarApi.InsertAllCompanys(myCompany));

                companys = await rentCarApi.GetAllCompanys();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < companys.Count; index++)
                    {
                        Companys c = companys[index];
                        if (c.CompanyName == "TestCompany" + test)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in companys");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in companys");
                    myCompany = companys[match];
                }

                Console.WriteLine("Count: " + companys.Count);

                Console.WriteLine("---------- Companys UPDATE ----------");

                myCompany.CompanyName = "UpdatedCompany" + test;

                Console.WriteLine(await rentCarApi.UpdateAllCompanys(myCompany));

                companys = await rentCarApi.GetAllCompanys();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < companys.Count; index++)
                    {
                        Companys c = companys[index];
                        if (c.Id == myCompany.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in companys");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in companys");
                    myCompany = companys[match];
                }

                Console.WriteLine(myCompany.CompanyName);


                Console.WriteLine("---------- Users GET ----------");

                UsersList users = await rentCarApi.GetAllUsers();

                for (int index = 0; index < users.Count; index++)
                {
                    Users u = users[index];
                    Console.WriteLine(u.Id + " " + u.Name);
                }

                Console.WriteLine("Count: " + users.Count);

                Console.WriteLine("---------- Users INSERT ----------");

                Users myUser = new Users()
                {
                    Name = "Test User",
                    Email = test + "@example.com",
                    Pass = Guid.NewGuid().ToString("N"),
                    RoleID = myRole,
                    IsActive = true
                };

                Console.WriteLine(await rentCarApi.InsertAllUsers(myUser));

                users = await rentCarApi.GetAllUsers();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < users.Count; index++)
                    {
                        Users u = users[index];
                        if (u.Email == test + "@example.com")
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in users");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in users");
                    myUser = users[match];
                }

                Console.WriteLine("Count: " + users.Count);

                Console.WriteLine("---------- Users UPDATE ----------");

                myUser.Name = "Updated User";

                Console.WriteLine(await rentCarApi.UpdateAllUsers(myUser));

                users = await rentCarApi.GetAllUsers();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < users.Count; index++)
                    {
                        Users u = users[index];
                        if (u.Id == myUser.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in users");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in users");
                    myUser = users[match];
                }

                Console.WriteLine(myUser.Name);


                Console.WriteLine("---------- Cars GET ----------");

                CarsList cars = await rentCarApi.GetAllCar();

                for (int index = 0; index < cars.Count; index++)
                {
                    Cars c = cars[index];
                    Console.WriteLine(c.Id + " " + c.Model);
                }

                Console.WriteLine("Count: " + cars.Count);

                Console.WriteLine("---------- Cars INSERT ----------");

                Cars myCar = new Cars()
                {
                    Company = myCompany,
                    Model = "Test Car",
                    Price = 100000,
                    CarYear = 2025,
                    CarNumber = number.ToString(),
                    Description = "Test car description",
                    OwnerShip = "00",
                    Kilometers = 10000,
                    IsSold = false
                };

                Console.WriteLine(await rentCarApi.InsertAllCar(myCar));

                cars = await rentCarApi.GetAllCar();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < cars.Count; index++)
                    {
                        Cars c = cars[index];
                        if (c.CarNumber == number.ToString())
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in cars");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in cars");
                    myCar = cars[match];
                }

                Console.WriteLine("Count: " + cars.Count);

                Console.WriteLine("---------- Cars UPDATE ----------");

                myCar.Price = 90000;

                Console.WriteLine(await rentCarApi.UpdateAllCar(myCar));

                cars = await rentCarApi.GetAllCar();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < cars.Count; index++)
                    {
                        Cars c = cars[index];
                        if (c.Id == myCar.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in cars");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in cars");
                    myCar = cars[match];
                }

                Console.WriteLine(myCar.Price);


                Cars secondCar = new Cars()
                {
                    Company = myCompany,
                    Model = "Second Test Car",
                    Price = 120000,
                    CarYear = 2025,
                    CarNumber = (number + 1).ToString(),
                    Description = "Second test car",
                    OwnerShip = "00",
                    Kilometers = 5000,
                    IsSold = false
                };

                await rentCarApi.InsertAllCar(secondCar);

                cars = await rentCarApi.GetAllCar();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < cars.Count; index++)
                    {
                        Cars c = cars[index];
                        if (c.CarNumber == (number + 1).ToString())
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in cars");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in cars");
                    secondCar = cars[match];
                }


                Console.WriteLine("---------- CarImages GET ----------");

                CarImagesList carImages =
                    await rentCarApi.GetAllCarImages();

                for (int index = 0; index < carImages.Count; index++)
                {
                    CarImages ci = carImages[index];
                    Console.WriteLine(ci.Id + " " + ci.ImageURL);
                }

                Console.WriteLine("Count: " + carImages.Count);

                Console.WriteLine("---------- CarImages INSERT ----------");

                CarImages myImage = new CarImages()
                {
                    CarID = myCar,
                    ImageURL = "https://example.com/" + test + ".jpg"
                };

                Console.WriteLine(await rentCarApi.InsertAllCarImages(myImage));

                carImages = await rentCarApi.GetAllCarImages();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < carImages.Count; index++)
                    {
                        CarImages ci = carImages[index];
                        if (ci.ImageURL == "https://example.com/" + test + ".jpg")
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in carImages");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in carImages");
                    myImage = carImages[match];
                }

                Console.WriteLine("Count: " + carImages.Count);

                Console.WriteLine("---------- CarImages UPDATE ----------");

                myImage.ImageURL = "https://example.com/updated" + test + ".jpg";

                Console.WriteLine(await rentCarApi.UpdateAllCarImages(myImage));

                carImages = await rentCarApi.GetAllCarImages();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < carImages.Count; index++)
                    {
                        CarImages ci = carImages[index];
                        if (ci.Id == myImage.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in carImages");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in carImages");
                    myImage = carImages[match];
                }

                Console.WriteLine(myImage.ImageURL);

                Console.WriteLine("---------- Favorites GET ----------");

                FavoritesList favorites =await rentCarApi.GetAllFavorites();

                for (int index = 0; index < favorites.Count; index++)
                {
                    Favorites f = favorites[index];
                    Console.WriteLine(f.Id);
                }

                Console.WriteLine("Count: " + favorites.Count);

                Console.WriteLine("---------- Favorites INSERT ----------");

                Favorites myFavorite = new Favorites()
                {
                    UserID = myUser,
                    CarID = myCar
                };

                Console.WriteLine(
                    await rentCarApi.InsertAllFavorites(myFavorite));

                favorites = await rentCarApi.GetAllFavorites();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < favorites.Count; index++)
                    {
                        Favorites f = favorites[index];
                        if (f.UserID.Id == myUser.Id && f.CarID.Id == myCar.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in favorites");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in favorites");
                    myFavorite = favorites[match];
                }

                Console.WriteLine("Count: " + favorites.Count);

                Console.WriteLine("---------- Favorites UPDATE ----------");

                myFavorite.CarID = secondCar;

                Console.WriteLine(await rentCarApi.UpdateAllFavorites(myFavorite));

                favorites = await rentCarApi.GetAllFavorites();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < favorites.Count; index++)
                    {
                        Favorites f = favorites[index];
                        if (f.Id == myFavorite.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in favorites");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in favorites");
                    myFavorite = favorites[match];
                }

                Console.WriteLine(myFavorite.CarID.Id);


                Console.WriteLine("---------- Inquiries GET ----------");

                InquiriesList inquiries =await rentCarApi.GetAllInquiries();

                for (int index = 0; index < inquiries.Count; index++)
                {
                    Inquiries i = inquiries[index];
                    Console.WriteLine(i.Id + " " + i.Message);
                }

                Console.WriteLine("Count: " + inquiries.Count);

                Console.WriteLine("---------- Inquiries INSERT ----------");

                Inquiries myInquiry = new Inquiries()
                {
                    UserID = myUser,
                    CarID = myCar,
                    Message = "Test Message " + test,
                    Inquiriesdate = DateTime.Now
                };

                Console.WriteLine(await rentCarApi.InsertAllInquiries(myInquiry));

                inquiries = await rentCarApi.GetAllInquiries();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < inquiries.Count; index++)
                    {
                        Inquiries i = inquiries[index];
                        if (i.Message == "Test Message " + test)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in inquiries");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in inquiries");
                    myInquiry = inquiries[match];
                }

                Console.WriteLine("Count: " + inquiries.Count);

                Console.WriteLine("---------- Inquiries UPDATE ----------");

                myInquiry.Message = "Updated Message " + test;

                Console.WriteLine(await rentCarApi.UpdateAllInquiries(myInquiry));

                inquiries = await rentCarApi.GetAllInquiries();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < inquiries.Count; index++)
                    {
                        Inquiries i = inquiries[index];
                        if (i.Id == myInquiry.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in inquiries");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in inquiries");
                    myInquiry = inquiries[match];
                }

                Console.WriteLine(myInquiry.Message);


                Console.WriteLine("---------- ElectricCars GET ----------");

                ElectricCarsList electricCars = await rentCarApi.GetAllElectricCars();

                for (int index = 0; index < electricCars.Count; index++)
                {
                    ElectricCars ec = electricCars[index];
                    Console.WriteLine(ec.Id + " " + ec.Model);
                }

                Console.WriteLine("Count: " + electricCars.Count);

                Console.WriteLine("---------- ElectricCars INSERT ----------");

                ElectricCars myElectricCar = new ElectricCars()
                {
                    Company = myCompany,
                    Model = "Test Electric Car",
                    Price = 150000,
                    CarYear = 2025,
                    CarNumber = (number + 2).ToString(),
                    Description = "Electric test car",
                    OwnerShip = "00",
                    Kilometers = 0,
                    IsSold = false,
                    BatteryCapacity = 80,
                    Range = 450,
                    ChargingTime = "45"
                };

                Console.WriteLine(await rentCarApi.InsertAllElectricCars(myElectricCar));

                electricCars = await rentCarApi.GetAllElectricCars();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < electricCars.Count; index++)
                    {
                        ElectricCars ec = electricCars[index];
                        if (ec.CarNumber == (number + 2).ToString())
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in electricCars");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in electricCars");
                    myElectricCar = electricCars[match];
                }

                Console.WriteLine("Count: " + electricCars.Count);

                Console.WriteLine("---------- ElectricCars UPDATE ----------");

                myElectricCar.Range = 500;

                Console.WriteLine(await rentCarApi.UpdateAllElectricCars(myElectricCar));

                electricCars = await rentCarApi.GetAllElectricCars();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < electricCars.Count; index++)
                    {
                        ElectricCars ec = electricCars[index];
                        if (ec.Id == myElectricCar.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in electricCars");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in electricCars");
                    myElectricCar = electricCars[match];
                }

                Console.WriteLine(myElectricCar.Range);

                Console.WriteLine("---------- Sales GET ----------");

                SalesList sales = await rentCarApi.GetAllSale();

                for (int index = 0; index < sales.Count; index++)
                {
                    Sales s = sales[index];
                    Console.WriteLine(s.Id + " " + s.SalePrice);
                }

                Console.WriteLine("Count: " + sales.Count);

                Console.WriteLine("---------- Sales INSERT ----------");

                Sales mySale = new Sales()
                {
                    Company = myCompany,
                    Model = "Test Sale Car",
                    Price = 100000,
                    CarYear = 2025,
                    CarNumber = (number + 3).ToString(),
                    Description = "Sale test car",
                    OwnerShip = "00",
                    Kilometers = 10000,
                    IsSold = true,
                    SalePrice = 95000,
                    SaleDate = DateTime.Now
                };

                Console.WriteLine(await rentCarApi.InsertAllSale(mySale));

                sales = await rentCarApi.GetAllSale();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < sales.Count; index++)
                    {
                        Sales s = sales[index];
                        if (s.CarNumber == (number + 3).ToString())
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in sales");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in sales");
                    mySale = sales[match];
                }

                Console.WriteLine("Count: " + sales.Count);

                Console.WriteLine("---------- Sales UPDATE ----------");

                mySale.SalePrice = 85000;

                Console.WriteLine(await rentCarApi.UpdateAllSale(mySale));

                sales = await rentCarApi.GetAllSale();

                {
                    // הבדיקה מצליחה רק אם נמצאה שורה אחת מתאימה.
                    int match = -1;
                    for (int index = 0; index < sales.Count; index++)
                    {
                        Sales s = sales[index];
                        if (s.Id == mySale.Id)
                        {
                            if (match != -1) throw new InvalidOperationException("Duplicate in sales");
                            match = index;
                        }
                    }
                    if (match == -1) throw new InvalidOperationException("Missing in sales");
                    mySale = sales[match];
                }

                Console.WriteLine(mySale.SalePrice);


                Console.WriteLine("========== DELETE TESTS ==========");


                Console.WriteLine("---------- Favorites DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllFavorites(myFavorite.Id));

                favorites = await rentCarApi.GetAllFavorites();

                Console.WriteLine("Count: " + favorites.Count);

                bool favoritesDeleted = true;
                for (int index = 0; index < favorites.Count; index++)
                {
                    Favorites f = favorites[index];
                    if (f.Id == myFavorite.Id) favoritesDeleted = false;
                }
                Console.WriteLine("Deleted: " + favoritesDeleted);


                Console.WriteLine("---------- Inquiries DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllInquiries(myInquiry.Id));

                inquiries = await rentCarApi.GetAllInquiries();

                Console.WriteLine("Count: " + inquiries.Count);

                bool inquiriesDeleted = true;
                for (int index = 0; index < inquiries.Count; index++)
                {
                    Inquiries i = inquiries[index];
                    if (i.Id == myInquiry.Id) inquiriesDeleted = false;
                }
                Console.WriteLine("Deleted: " + inquiriesDeleted);


                Console.WriteLine("---------- CarImages DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllCarImages(myImage.Id));

                carImages = await rentCarApi.GetAllCarImages();

                Console.WriteLine("Count: " + carImages.Count);

                bool carImagesDeleted = true;
                for (int index = 0; index < carImages.Count; index++)
                {
                    CarImages ci = carImages[index];
                    if (ci.Id == myImage.Id) carImagesDeleted = false;
                }
                Console.WriteLine("Deleted: " + carImagesDeleted);


                Console.WriteLine("---------- Sales DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllSales(mySale.Id));

                sales = await rentCarApi.GetAllSale();

                Console.WriteLine("Count: " + sales.Count);

                bool salesDeleted = true;
                for (int index = 0; index < sales.Count; index++)
                {
                    Sales s = sales[index];
                    if (s.Id == mySale.Id) salesDeleted = false;
                }
                Console.WriteLine("Deleted: " + salesDeleted);


                Console.WriteLine("---------- ElectricCars DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllElectricCars(myElectricCar.Id));

                electricCars = await rentCarApi.GetAllElectricCars();

                Console.WriteLine("Count: " + electricCars.Count);

                bool electricCarsDeleted = true;
                for (int index = 0; index < electricCars.Count; index++)
                {
                    ElectricCars ec = electricCars[index];
                    if (ec.Id == myElectricCar.Id) electricCarsDeleted = false;
                }
                Console.WriteLine("Deleted: " + electricCarsDeleted);


                Console.WriteLine("---------- Cars DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllCar(myCar.Id));

                Console.WriteLine(await rentCarApi.DeleteAllCar(secondCar.Id));

                cars = await rentCarApi.GetAllCar();

                Console.WriteLine("Count: " + cars.Count);

                bool carsDeleted = true;
                for (int index = 0; index < cars.Count; index++)
                {
                    Cars c = cars[index];
                    if (c.Id == myCar.Id || c.Id == secondCar.Id) carsDeleted = false;
                }
                Console.WriteLine("Deleted: " + carsDeleted);


                Console.WriteLine("---------- Users DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllUsers(myUser.Id));

                users = await rentCarApi.GetAllUsers();

                Console.WriteLine("Count: " + users.Count);

                bool usersDeleted = true;
                for (int index = 0; index < users.Count; index++)
                {
                    Users u = users[index];
                    if (u.Id == myUser.Id) usersDeleted = false;
                }
                Console.WriteLine("Deleted: " + usersDeleted);


                Console.WriteLine("---------- Companys DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllCompanys(myCompany.Id));

                companys = await rentCarApi.GetAllCompanys();

                Console.WriteLine("Count: " + companys.Count);

                bool companysDeleted = true;
                for (int index = 0; index < companys.Count; index++)
                {
                    Companys c = companys[index];
                    if (c.Id == myCompany.Id) companysDeleted = false;
                }
                Console.WriteLine("Deleted: " + companysDeleted);


                Console.WriteLine("---------- Role DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllRole(myRole.Id));

                roles = await rentCarApi.GetAllRole();

                Console.WriteLine("Count: " + roles.Count);

                bool rolesDeleted = true;
                for (int index = 0; index < roles.Count; index++)
                {
                    Role r = roles[index];
                    if (r.Id == myRole.Id) rolesDeleted = false;
                }
                Console.WriteLine("Deleted: " + rolesDeleted);

            }
            catch (Exception ex)
            {
                Console.WriteLine("---------- ERROR ----------");

                Console.WriteLine(ex.ToString());
            }

            Console.ReadLine();
        }

    }
}
