using AutoMapper;
using HotelProject.BusinessLayer.Abstract;
using HotelProject.DtoLayer.GuestDtos;
using HotelProject.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HotelProject.WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class GuestsController : ControllerBase
	{
		private readonly IGuestService _guestService;
		private readonly IMapper _mapper;

		public GuestsController(IGuestService guestService, IMapper mapper)
		{
			_guestService = guestService;
			_mapper = mapper;
		}

		[HttpGet]
		public IActionResult GuestList()
		{
			return Ok(_mapper.Map<List<ResultGuestDto>>(_guestService.TGetListAll()));
		}

		[HttpPost]
		public IActionResult GuestAdd(CreateGuestDto createGuestDto)
		{
			var value = _mapper.Map<Guest>(createGuestDto);
			_guestService.TInsert(value);
			return Ok();
		}

		[HttpDelete("{id}")]
		public IActionResult GuestDelete(int id)
		{
			_guestService.TDelete(_guestService.TGetByID(id));
			return Ok();
		}

		[HttpPut]
		public IActionResult GuestUpdate(UpdateGuestDto updateGuestDto)
		{
			var value = _mapper.Map<Guest>(updateGuestDto);
			_guestService.TUpdate(value);
			return Ok();
		}

		[HttpGet("{id}")]
		public IActionResult GuestGet(int id)
		{
			var value = _guestService.TGetByID(id);
			return Ok(_mapper.Map<GetGuestDto>(value));
		}
	}
}
