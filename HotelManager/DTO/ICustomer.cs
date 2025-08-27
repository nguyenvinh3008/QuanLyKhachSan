using System;

namespace HotelManager.DTO
{
	public interface ICustomer
	{
		int Id { get; set; }
		string IdCard { get; set; }
		string Name { get; set; }
		int IdCustomerType { get; set; }
		DateTime DateOfBirth { get; set; }
		string Address { get; set; }
		int PhoneNumber { get; set; }
		string Sex { get; set; }
		string Nationality { get; set; }
	}
}


