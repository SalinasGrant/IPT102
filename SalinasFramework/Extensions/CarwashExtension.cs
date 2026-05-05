using Dapper;
using Domain.Models;

namespace SalinasFramework.Extensions
{
    public static class CarwashExtensions
    {
        public static DynamicParameters ToCreateCarwashDynamicParameters(this Carwash carwash)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Customersname", carwash.Customersname);
            parameters.Add("@Contactnumber", carwash.Contactnumber);
            parameters.Add("@Carmodel", carwash.Carmodel);
            parameters.Add("@Carcolor", carwash.Carcolor);

            return parameters;
        }

        public static DynamicParameters ToCarwashDynamicParameters(this Carwash carwash)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CarID", carwash.CarID);
            parameters.Add("@Customersname", carwash.Customersname);
            parameters.Add("@Contactnumber", carwash.Contactnumber);
            parameters.Add("@Carmodel", carwash.Carmodel);
            parameters.Add("@Carcolor", carwash.Carcolor);

            return parameters;
        }

        public static DynamicParameters ToDeleteCarwashDynamicParameters(this Carwash carwash)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CarID", carwash.CarID);

            return parameters;
        }
    }
}
