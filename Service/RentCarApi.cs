using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;


namespace Service
{
    public class RentCarApi : IApi
    {
        private readonly AccountService accounts = new AccountService();
        public Task<AccountResult> Login(LoginRequest request)
        {
            return accounts.Login(request);
        }
        public Task<AccountResult> Register(RegisterRequest request)
        {
            return accounts.Register(request);
        }
        public Task<AccountResult> Forgot(EmailRequest request)
        {
            return accounts.Forgot(request);
        }
        public Task<AccountResult> VerifyCode(VerifyRequest request)
        {
            return accounts.VerifyCode(request);
        }
        public Task<AccountResult> ResetPassword(ResetRequest request)
        {
            return accounts.ResetPassword(request);
        }
        public Task<AccountResult> Logout()
        {
            return accounts.Logout();
        }
        string uri;
        public HttpClient client;
        public RentCarApi()
        {
            //uri = "http://localhost:5047";
            uri = "https://68w51k99-5047.euw.devtunnels.ms";
            client = new HttpClient();
        }

        // מחכים לתשובה מהשרת ומקבלים את הנתונים כרשימה של עצמים.
        // GET
        public async Task<CarsList> GetAllCar()
        {
            return await client.GetFromJsonAsync<CarsList>(uri + "/api/ApiSelect/SelectAllCars");
        }

        public async Task<CarImagesList> GetAllCarImages()
        {
            return await client.GetFromJsonAsync<CarImagesList>(uri + "/api/ApiSelect/SelectAllCarImages");
        }

        public async Task<CompanysList> GetAllCompanys()
        {
            return await client.GetFromJsonAsync<CompanysList>(uri + "/api/ApiSelect/SelectAllCompanys");
        }

        public async Task<ElectricCarsList> GetAllElectricCars()
        {
            return await client.GetFromJsonAsync<ElectricCarsList>(uri + "/api/ApiSelect/SelectAllElectricCars");
        }

        public async Task<FavoritesList> GetAllFavorites()
        {
            return await client.GetFromJsonAsync<FavoritesList>(uri + "/api/ApiSelect/SelectAllFavorites");
        }

        public async Task<InquiriesList> GetAllInquiries()
        {
            return await client.GetFromJsonAsync<InquiriesList>(uri + "/api/ApiSelect/SelectAllInquiries");
        }

        public async Task<RoleList> GetAllRole()
        {
            return await client.GetFromJsonAsync<RoleList>(uri + "/api/ApiSelect/SelectAllRole");
        }

        public async Task<SalesList> GetAllSale()
        {
            return await client.GetFromJsonAsync<SalesList>(uri + "/api/ApiSelect/SelectAllSales");
        }
        public async Task<UsersList> GetAllUsers()
        {
            return await client.GetFromJsonAsync<UsersList>(uri + "/api/ApiSelect/SelectAllUsers");
        }
        //Update
        public async Task<int> UpdateAllCar(Cars cars)
        {
            // מחזירים 1 אם השרת אישר את הפעולה ו־0 אם התקבלה תשובת שגיאה.
            using HttpResponseMessage response = await client.PutAsJsonAsync<Cars>(uri + "/api/ApiUpdate/UpdateCars", cars);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllCarImages(CarImages carImages)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<CarImages>(uri + "/api/ApiUpdate/UpdateCarImages", carImages);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllCompanys(Companys companys)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<Companys>(uri + "/api/ApiUpdate/UpdateCompanys", companys);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllElectricCars(ElectricCars electricCars)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<ElectricCars>(uri + "/api/ApiUpdate/UpdateElectricCars", electricCars);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllFavorites(Favorites favorites)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<Favorites>(uri + "/api/ApiUpdate/UpdateFavorites", favorites);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllInquiries(Inquiries inquiries)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<Inquiries>(uri + "/api/ApiUpdate/UpdateInquiries", inquiries);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllRole(Role role)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<Role>(uri + "/api/ApiUpdate/UpdateRole", role);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllSale(Sales sales)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<Sales>(uri + "/api/ApiUpdate/UpdateSales", sales);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> UpdateAllUsers(Users users)
        {
            using HttpResponseMessage response = await client.PutAsJsonAsync<Users>(uri + "/api/ApiUpdate/UpdateUsers", users);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        //Insert
        public async Task<int> InsertAllCar(Cars cars)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Cars>(uri + "/api/ApiInsert/InsertCars", cars);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllCarImages(CarImages carImages)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<CarImages>(uri + "/api/ApiInsert/InsertCarImages", carImages);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllCompanys(Companys companys)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Companys>(uri + "/api/ApiInsert/InsertCompanys", companys);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllElectricCars(ElectricCars electricCars)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<ElectricCars>(uri + "/api/ApiInsert/InsertElectricCars", electricCars);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllFavorites(Favorites favorites)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Favorites>(uri + "/api/ApiInsert/InsertFavorites", favorites);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllInquiries(Inquiries inquiries)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Inquiries>(uri + "/api/ApiInsert/InsertInquiries", inquiries);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllRole(Role role)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Role>(uri + "/api/ApiInsert/InsertRole", role);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllSale(Sales sales)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Sales>(uri + "/api/ApiInsert/InsertSales", sales);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> InsertAllUsers(Users users)
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync<Users>(uri + "/api/ApiInsert/InsertUsers", users);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        // DELETE
        public async Task<int> DeleteAllCar(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCars/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllCarImages(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCarImages/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllCompanys(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteCompanys/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllElectricCars(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteElectricCars/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllFavorites(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteFavorites/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllInquiries(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteInquiries/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllRole(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteRole/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllSales(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteSales/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }

        public async Task<int> DeleteAllUsers(int id)
        {
            using HttpResponseMessage response = await client.DeleteAsync(uri + "/api/ApiDelete/DeleteUsers/" + id);
            if (response.IsSuccessStatusCode) return 1;
            return 0;
        }
    }
}
