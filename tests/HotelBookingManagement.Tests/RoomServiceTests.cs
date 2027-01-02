using System;
using System.Collections.Generic;
using System.Linq;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;
using Xunit;

namespace HotelBookingManagement.Tests;

/// <summary>
/// Unit Tests cho RoomService (Task TEST02 - TV02)
/// </summary>
[Collection("Authorization session")]
public class RoomServiceTests
{
	private readonly FakeRoomRepository _roomRepo = new();
	private readonly FakeRoomTypeRepository _roomTypeRepo = new();
	private readonly FakeUserRepository _users;
	private readonly RoomService _service;

	public RoomServiceTests()
	{
		_users = AuthorizationTestSession.Login("Manager");
		_service = new RoomService(_roomRepo, _roomTypeRepo, _users);
	}

	private int SeedRoomType(string name = "Standard", int capacity = 2, decimal price = 500_000m)
	{
		return _service.CreateRoomType(new RoomType
		{
			Name = name,
			Capacity = capacity,
			PricePerNight = price
		});
	}

	[Fact]
	public void CreateRoomType_Valid_ReturnsId()
	{
		int id = SeedRoomType("Deluxe", 3, 900_000m);

		Assert.True(id > 0);
		Assert.Equal("Deluxe", _service.GetRoomTypeById(id)?.Name);
	}

	[Fact]
	public void CreateRoomType_DuplicateName_ThrowsArgumentException()
	{
		SeedRoomType("VIP");

		Assert.Throws<ArgumentException>(() => SeedRoomType("VIP"));
	}

	[Fact]
	public void CreateRoomType_InvalidCapacityOrPrice_ThrowsArgumentException()
	{
		Assert.Throws<ArgumentException>(() => SeedRoomType("BadCap", 0, 500_000m));
		Assert.Throws<ArgumentException>(() => SeedRoomType("BadPrice", 2, -100m));
	}

	[Fact]
	public void UpdateRoomType_Valid_UpdatesAndPersistsNewValues()
	{
		int id = SeedRoomType("Standard", 2, 500_000m);

		bool updated = _service.UpdateRoomType(new RoomType
		{
			RoomTypeId = id,
			Name = "Standard Plus",
			Capacity = 3,
			PricePerNight = 650_000m
		});

		Assert.True(updated);
		var saved = _service.GetRoomTypeById(id);
		Assert.NotNull(saved);
		Assert.Equal("Standard Plus", saved!.Name);
		Assert.Equal(3, saved.Capacity);
		Assert.Equal(650_000m, saved.PricePerNight);
	}

	[Fact]
	public void DeleteRoomType_Unused_RemovesRoomType()
	{
		int id = SeedRoomType("Temporary", 2, 400_000m);

		bool deleted = _service.DeleteRoomType(id);

		Assert.True(deleted);
		Assert.Null(_service.GetRoomTypeById(id));
	}

	[Fact]
	public void CreateRoom_Valid_NormalizesRoomNumberAndReturnsId()
	{
		int typeId = SeedRoomType();

		int roomId = _service.CreateRoom(new Room
		{
			RoomNumber = "p101",
			RoomTypeId = typeId,
			Floor = 1,
			Status = "AVAILABLE"
		});

		Assert.True(roomId > 0);
		Assert.Equal("P101", _service.GetRoomById(roomId)?.RoomNumber);
	}

	[Fact]
	public void CreateRoom_DuplicateRoomNumber_ThrowsArgumentException()
	{
		int typeId = SeedRoomType();
		_service.CreateRoom(new Room { RoomNumber = "101", RoomTypeId = typeId, Floor = 1 });

		Assert.Throws<ArgumentException>(() =>
			_service.CreateRoom(new Room { RoomNumber = "101", RoomTypeId = typeId, Floor = 1 }));
	}

	[Fact]
	public void UpdateRoom_PreservesExistingStatus()
	{
		int typeId = SeedRoomType();
		int roomId = _service.CreateRoom(new Room { RoomNumber = "102", RoomTypeId = typeId, Floor = 1, Status = "RESERVED" });

		bool updated = _service.UpdateRoom(new Room
		{
			RoomId = roomId,
			RoomNumber = "102",
			RoomTypeId = typeId,
			Floor = 2,
			Status = "AVAILABLE"
		});

		Assert.True(updated);
		Assert.Equal("RESERVED", _service.GetRoomById(roomId)?.Status);
		Assert.Equal(2, _service.GetRoomById(roomId)?.Floor);
	}

	[Theory]
	[InlineData("OCCUPIED")]
	[InlineData("RESERVED")]
	public void DeleteRoom_OccupiedOrReserved_ThrowsInvalidOperationException(string status)
	{
		int typeId = SeedRoomType();
		int roomId = _service.CreateRoom(new Room { RoomNumber = "201", RoomTypeId = typeId, Floor = 2, Status = status });

		Assert.Throws<InvalidOperationException>(() => _service.DeleteRoom(roomId));
	}

	[Fact]
	public void DeleteRoom_Available_RemovesRoom()
	{
		int typeId = SeedRoomType();
		int roomId = _service.CreateRoom(new Room { RoomNumber = "202", RoomTypeId = typeId, Floor = 2, Status = "AVAILABLE" });

		bool deleted = _service.DeleteRoom(roomId);

		Assert.True(deleted);
		Assert.Null(_service.GetRoomById(roomId));
	}

	[Theory]
	[InlineData("AVAILABLE", "RESERVED", true)]
	[InlineData("RESERVED", "OCCUPIED", true)]
	[InlineData("OCCUPIED", "CLEANING", true)]
	[InlineData("CLEANING", "AVAILABLE", true)]
	[InlineData("MAINTENANCE", "AVAILABLE", true)]
	[InlineData("AVAILABLE", "OCCUPIED", false)]
	[InlineData("OCCUPIED", "AVAILABLE", false)]
	[InlineData("CLEANING", "OCCUPIED", false)]
	public void ValidateStatusTransition_FollowsBusinessRules(string current, string next, bool expected)
	{
		bool actual = _service.ValidateStatusTransition(current, next, out _);

		Assert.Equal(expected, actual);
	}

	[Theory]
	[InlineData("CLEANING", RoomStatusAction.FinishMaintenance)]
	[InlineData("MAINTENANCE", RoomStatusAction.FinishCleaning)]
	public void ApplyStatusAction_RejectsWrongCompletion(string status, RoomStatusAction action)
	{
		int id = _service.CreateRoom(new Room { RoomNumber = "504", RoomTypeId = SeedRoomType(), Floor = 5, Status = status });

		Assert.False(_service.CanApplyStatusAction(status, action));
		Assert.Throws<InvalidOperationException>(() => _service.ApplyStatusAction(id, status, action));
		Assert.Equal(status, _roomRepo.GetById(id)!.Status);
	}

	[Fact]
	public void ApplyStatusAction_StoresAndClearsMaintenanceNoteWithoutChangingDescription()
	{
		int id = _service.CreateRoom(new Room
		{
			RoomNumber = "504", RoomTypeId = SeedRoomType(), Floor = 5, Description = "Có ban công"
		});

		Assert.True(_service.ApplyStatusAction(id, "AVAILABLE", RoomStatusAction.ReportMaintenance, "Sơn lại ban công"));
		Assert.Equal("Sơn lại ban công", _roomRepo.GetById(id)!.StatusNote);
		Assert.False(_service.ApplyStatusAction(id, "CLEANING", RoomStatusAction.FinishCleaning));
		Assert.Equal("MAINTENANCE", _roomRepo.GetById(id)!.Status);
		Assert.True(_service.ApplyStatusAction(id, "MAINTENANCE", RoomStatusAction.FinishMaintenance));
		Assert.Equal("AVAILABLE", _roomRepo.GetById(id)!.Status);
		Assert.Null(_roomRepo.GetById(id)!.StatusNote);
		Assert.Equal("Có ban công", _roomRepo.GetById(id)!.Description);
	}

	[Fact]
	public void GetRoomStatusSummary_CountsAllStatusesCorrectly()
	{
		int typeId = SeedRoomType();
		_service.CreateRoom(new Room { RoomNumber = "101", RoomTypeId = typeId, Floor = 1, Status = "AVAILABLE" });
		_service.CreateRoom(new Room { RoomNumber = "102", RoomTypeId = typeId, Floor = 1, Status = "RESERVED" });
		_service.CreateRoom(new Room { RoomNumber = "103", RoomTypeId = typeId, Floor = 1, Status = "OCCUPIED" });
		_service.CreateRoom(new Room { RoomNumber = "104", RoomTypeId = typeId, Floor = 1, Status = "CLEANING" });
		_service.CreateRoom(new Room { RoomNumber = "105", RoomTypeId = typeId, Floor = 1, Status = "MAINTENANCE" });

		var summary = _service.GetRoomStatusSummary();

		Assert.Equal((5, 1, 1, 1, 1, 1), summary);
	}

	internal sealed class FakeRoomTypeRepository : IRoomTypeRepository
	{
		private readonly List<RoomType> _items = new();
		private int _nextId = 1;

		public IEnumerable<RoomType> GetAll() => _items.ToList();
		public RoomType? GetById(int roomTypeId) => _items.FirstOrDefault(rt => rt.RoomTypeId == roomTypeId);
		public RoomType? GetByName(string name) => _items.FirstOrDefault(rt => string.Equals(rt.Name, name, StringComparison.OrdinalIgnoreCase));

		public int Add(RoomType roomType)
		{
			roomType.RoomTypeId = _nextId++;
			_items.Add(roomType);
			return roomType.RoomTypeId;
		}

		public bool Update(RoomType roomType)
		{
			int idx = _items.FindIndex(rt => rt.RoomTypeId == roomType.RoomTypeId);
			if (idx < 0) return false;
			_items[idx] = roomType;
			return true;
		}

		public bool Delete(int roomTypeId) => _items.RemoveAll(rt => rt.RoomTypeId == roomTypeId) > 0;
		public bool ExistsByName(string name, int? excludeRoomTypeId = null) =>
			_items.Any(rt => string.Equals(rt.Name, name, StringComparison.OrdinalIgnoreCase) &&
				(!excludeRoomTypeId.HasValue || rt.RoomTypeId != excludeRoomTypeId.Value));
	}

	internal sealed class FakeRoomRepository : IRoomRepository
	{
		private readonly List<Room> _items = new();
		private int _nextId = 1;

		public IEnumerable<Room> GetAll() => _items.ToList();
		public Room? GetById(int roomId) => _items.FirstOrDefault(r => r.RoomId == roomId);
		public Room? GetByRoomNumber(string roomNumber) => _items.FirstOrDefault(r => r.RoomNumber == roomNumber);

		public IEnumerable<Room> GetByFilter(int? roomTypeId = null, string? status = null, int? floor = null) =>
			_items.Where(r =>
				(!roomTypeId.HasValue || r.RoomTypeId == roomTypeId.Value) &&
				(string.IsNullOrWhiteSpace(status) || r.Status == status) &&
				(!floor.HasValue || r.Floor == floor.Value));

		public IEnumerable<Room> GetAvailableRooms(int? roomTypeId = null) => GetByFilter(roomTypeId, "AVAILABLE");
		public IEnumerable<Room> GetAvailableRoomsByDateRange(DateTime checkIn, DateTime checkOut, int? roomTypeId = null) =>
			GetAvailableRooms(roomTypeId);

		public int Add(Room room)
		{
			room.RoomId = _nextId++;
			_items.Add(room);
			return room.RoomId;
		}

		public bool Update(Room room)
		{
			int idx = _items.FindIndex(r => r.RoomId == room.RoomId);
			if (idx < 0) return false;
			_items[idx] = room;
			return true;
		}

		public bool UpdateStatus(int roomId, string expectedStatus, string newStatus, string? statusNote)
		{
			var room = GetById(roomId);
			if (room == null || room.Status != expectedStatus) return false;
			room.Status = newStatus;
			room.StatusNote = statusNote;
			return true;
		}

		public bool Delete(int roomId) => _items.RemoveAll(r => r.RoomId == roomId) > 0;
		public bool ExistsByRoomNumber(string roomNumber, int? excludeRoomId = null) =>
			_items.Any(r => r.RoomNumber == roomNumber && (!excludeRoomId.HasValue || r.RoomId != excludeRoomId.Value));
		public int CountByStatus(string status) => _items.Count(r => r.Status == status);
	}
}
