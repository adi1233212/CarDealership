using Service;
using System;
using System.Linq;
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

                foreach (Role r in roles)
                {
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

                myRole = roles.Single(
                    r => r.RoleName == "TestRole" + test);

                Console.WriteLine("Count: " + roles.Count);

                Console.WriteLine("---------- Role UPDATE ----------");

                myRole.RoleName = "UpdatedRole" + test;

                Console.WriteLine(await rentCarApi.UpdateAllRole(myRole));

                roles = await rentCarApi.GetAllRole();

                myRole = roles.Single(r => r.Id == myRole.Id);

                Console.WriteLine(myRole.RoleName);


                Console.WriteLine("\n---------- Companys GET ----------");

                CompanysList companys = await rentCarApi.GetAllCompanys();

                foreach (Companys c in companys)
                {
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

                myCompany = companys.Single(c => c.CompanyName == "TestCompany" + test);

                Console.WriteLine("Count: " + companys.Count);

                Console.WriteLine("---------- Companys UPDATE ----------");

                myCompany.CompanyName = "UpdatedCompany" + test;

                Console.WriteLine(await rentCarApi.UpdateAllCompanys(myCompany));

                companys = await rentCarApi.GetAllCompanys();

                myCompany = companys.Single(c => c.Id == myCompany.Id);

                Console.WriteLine(myCompany.CompanyName);


                Console.WriteLine("---------- Users GET ----------");

                UsersList users = await rentCarApi.GetAllUsers();

                foreach (Users u in users)
                {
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

                myUser = users.Single(u => u.Email == test + "@example.com");

                Console.WriteLine("Count: " + users.Count);

                Console.WriteLine("---------- Users UPDATE ----------");

                myUser.Name = "Updated User";

                Console.WriteLine(await rentCarApi.UpdateAllUsers(myUser));

                users = await rentCarApi.GetAllUsers();

                myUser = users.Single(u => u.Id == myUser.Id);

                Console.WriteLine(myUser.Name);


                Console.WriteLine("---------- Cars GET ----------");

                CarsList cars = await rentCarApi.GetAllCar();

                foreach (Cars c in cars)
                {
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

                myCar = cars.Single(c => c.CarNumber == number.ToString());

                Console.WriteLine("Count: " + cars.Count);

                Console.WriteLine("---------- Cars UPDATE ----------");

                myCar.Price = 90000;

                Console.WriteLine(await rentCarApi.UpdateAllCar(myCar));

                cars = await rentCarApi.GetAllCar();

                myCar = cars.Single(c => c.Id == myCar.Id);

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

                secondCar = cars.Single(
                    c => c.CarNumber == (number + 1).ToString());


                Console.WriteLine("---------- CarImages GET ----------");

                CarImagesList carImages =
                    await rentCarApi.GetAllCarImages();

                foreach (CarImages ci in carImages)
                {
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

                myImage = carImages.Single(
                    ci => ci.ImageURL == "https://example.com/" + test + ".jpg");

                Console.WriteLine("Count: " + carImages.Count);

                Console.WriteLine("---------- CarImages UPDATE ----------");

                myImage.ImageURL = "https://example.com/updated" + test + ".jpg";

                Console.WriteLine(await rentCarApi.UpdateAllCarImages(myImage));

                carImages = await rentCarApi.GetAllCarImages();

                myImage = carImages.Single(ci => ci.Id == myImage.Id);

                Console.WriteLine(myImage.ImageURL);



                Console.WriteLine("---------- Favorites GET ----------");

                FavoritesList favorites =await rentCarApi.GetAllFavorites();

                foreach (Favorites f in favorites)
                {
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

                myFavorite = favorites.Single(f => f.UserID.Id == myUser.Id && f.CarID.Id == myCar.Id);

                Console.WriteLine("Count: " + favorites.Count);

                Console.WriteLine("---------- Favorites UPDATE ----------");

                myFavorite.CarID = secondCar;

                Console.WriteLine(await rentCarApi.UpdateAllFavorites(myFavorite));

                favorites = await rentCarApi.GetAllFavorites();

                myFavorite = favorites.Single(f => f.Id == myFavorite.Id);

                Console.WriteLine(myFavorite.CarID.Id);


                Console.WriteLine("---------- Inquiries GET ----------");

                InquiriesList inquiries =await rentCarApi.GetAllInquiries();

                foreach (Inquiries i in inquiries)
                {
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

                myInquiry = inquiries.Single(i => i.Message == "Test Message " + test);

                Console.WriteLine("Count: " + inquiries.Count);

                Console.WriteLine("---------- Inquiries UPDATE ----------");

                myInquiry.Message = "Updated Message " + test;

                Console.WriteLine(await rentCarApi.UpdateAllInquiries(myInquiry));

                inquiries = await rentCarApi.GetAllInquiries();

                myInquiry = inquiries.Single(i => i.Id == myInquiry.Id);

                Console.WriteLine(myInquiry.Message);


                Console.WriteLine("---------- ElectricCars GET ----------");

                ElectricCarsList electricCars = await rentCarApi.GetAllElectricCars();

                foreach (ElectricCars ec in electricCars)
                {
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

                myElectricCar = electricCars.Single(ec => ec.CarNumber == (number + 2).ToString());

                Console.WriteLine("Count: " + electricCars.Count);

                Console.WriteLine("---------- ElectricCars UPDATE ----------");

                myElectricCar.Range = 500;

                Console.WriteLine(await rentCarApi.UpdateAllElectricCars(myElectricCar));

                electricCars = await rentCarApi.GetAllElectricCars();

                myElectricCar = electricCars.Single(ec => ec.Id == myElectricCar.Id);

                Console.WriteLine(myElectricCar.Range);

                Console.WriteLine("---------- Sales GET ----------");

                SalesList sales = await rentCarApi.GetAllSale();

                foreach (Sales s in sales)
                {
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

                mySale = sales.Single(s => s.CarNumber == (number + 3).ToString());

                Console.WriteLine("Count: " + sales.Count);

                Console.WriteLine("---------- Sales UPDATE ----------");

                mySale.SalePrice = 85000;

                Console.WriteLine(await rentCarApi.UpdateAllSale(mySale));

                sales = await rentCarApi.GetAllSale();

                mySale = sales.Single(s => s.Id == mySale.Id);

                Console.WriteLine(mySale.SalePrice);


                Console.WriteLine("========== DELETE TESTS ==========");


                Console.WriteLine("---------- Favorites DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllFavorites(myFavorite.Id));

                favorites = await rentCarApi.GetAllFavorites();

                Console.WriteLine("Count: " + favorites.Count);

                Console.WriteLine("Deleted: " + !favorites.Any(f => f.Id == myFavorite.Id));


                Console.WriteLine("---------- Inquiries DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllInquiries(myInquiry.Id));

                inquiries = await rentCarApi.GetAllInquiries();

                Console.WriteLine("Count: " + inquiries.Count);

                Console.WriteLine("Deleted: " + !inquiries.Any(i => i.Id == myInquiry.Id));


                Console.WriteLine("---------- CarImages DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllCarImages(myImage.Id));

                carImages = await rentCarApi.GetAllCarImages();

                Console.WriteLine("Count: " + carImages.Count);

                Console.WriteLine("Deleted: " + !carImages.Any(ci => ci.Id == myImage.Id));


                Console.WriteLine("---------- Sales DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllSales(mySale.Id));

                sales = await rentCarApi.GetAllSale();

                Console.WriteLine("Count: " + sales.Count);

                Console.WriteLine("Deleted: " + !sales.Any(s => s.Id == mySale.Id));


                Console.WriteLine("---------- ElectricCars DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllElectricCars(myElectricCar.Id));

                electricCars = await rentCarApi.GetAllElectricCars();

                Console.WriteLine("Count: " + electricCars.Count);

                Console.WriteLine("Deleted: " + !electricCars.Any(ec => ec.Id == myElectricCar.Id));


                Console.WriteLine("---------- Cars DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllCar(myCar.Id));

                Console.WriteLine(await rentCarApi.DeleteAllCar(secondCar.Id));

                cars = await rentCarApi.GetAllCar();

                Console.WriteLine("Count: " + cars.Count);

                Console.WriteLine("Deleted: " +
                    !cars.Any(c => c.Id == myCar.Id ||
                                   c.Id == secondCar.Id));


                Console.WriteLine("---------- Users DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllUsers(myUser.Id));

                users = await rentCarApi.GetAllUsers();

                Console.WriteLine("Count: " + users.Count);

                Console.WriteLine("Deleted: " + !users.Any(u => u.Id == myUser.Id));


                Console.WriteLine("---------- Companys DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllCompanys(myCompany.Id));

                companys = await rentCarApi.GetAllCompanys();

                Console.WriteLine("Count: " + companys.Count);

                Console.WriteLine("Deleted: " + !companys.Any(c => c.Id == myCompany.Id));


                Console.WriteLine("---------- Role DELETE ----------");

                Console.WriteLine(await rentCarApi.DeleteAllRole(myRole.Id));

                roles = await rentCarApi.GetAllRole();

                Console.WriteLine("Count: " + roles.Count);

                Console.WriteLine("Deleted: " + !roles.Any(r => r.Id == myRole.Id));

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
