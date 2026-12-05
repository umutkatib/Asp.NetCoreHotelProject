using HotelProject.DataAccessLayer.Abstract;
using HotelProject.DataAccessLayer.Concrete;
using HotelProject.DataAccessLayer.Repositories;
using HotelProject.EntityLayer.Concrete;

namespace HotelProject.DataAccessLayer.EntityFramework
{
	public class EfGuestDal : GenericRepository<Guest>, IGuestDal
	{
		public EfGuestDal(HotelProjectContext context) : base(context)
		{
		}
	}
}
