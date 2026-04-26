using Assigment.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Driver_repo
{
    public class repo_driver:IDriver
    {
        AppdbContext db;
        public repo_driver(AppdbContext context)
        {
            db=context;
        }
        public List<Driver> returnalldrivers()
        {
            var drivers=db.Drivers.Include(a=>a.User).ToList();
            return drivers;
        }
        public void Createdriver(Driver driver)
        {
            db.Drivers.Add(driver);
            db.SaveChanges();
        }
        public Driver getdriverbyid(int id)
        {
            var driver = db.Drivers.Include(a=>a.User).FirstOrDefault(a=>a.DriverId==id);
            return driver;
        }
        public void Updatedriver(Driver driver)
        {
            db.Drivers.Update(driver);
            db.SaveChanges();
        }

    }
}
