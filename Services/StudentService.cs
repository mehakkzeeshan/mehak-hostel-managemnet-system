using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HostelManagementFrontend.Data;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.Include(s => s.Room).ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.Include(s => s.Room).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Student student)
        {
            if (student.RoomId.HasValue)
            {
                var room = await _context.Rooms.FindAsync(student.RoomId.Value);
                if (room != null)
                {
                    room.CurrentOccupancy++;
                    if (room.CurrentOccupancy >= room.MaxOccupancy)
                    {
                        room.Status = "Full";
                    }
                    else
                    {
                        room.Status = "Available";
                    }
                    student.RoomNo = room.RoomNo;
                }
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            var existing = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == student.Id);
            if (existing != null)
            {
                if (existing.RoomId != student.RoomId)
                {
                    if (existing.RoomId.HasValue)
                    {
                        var oldRoom = await _context.Rooms.FindAsync(existing.RoomId.Value);
                        if (oldRoom != null)
                        {
                            oldRoom.CurrentOccupancy = Math.Max(0, oldRoom.CurrentOccupancy - 1);
                            oldRoom.Status = "Available";
                        }
                    }
                    if (student.RoomId.HasValue)
                    {
                        var newRoom = await _context.Rooms.FindAsync(student.RoomId.Value);
                        if (newRoom != null)
                        {
                            newRoom.CurrentOccupancy++;
                            if (newRoom.CurrentOccupancy >= newRoom.MaxOccupancy)
                            {
                                newRoom.Status = "Full";
                            }
                            student.RoomNo = newRoom.RoomNo;
                        }
                    }
                    else
                    {
                        student.RoomNo = string.Empty;
                    }
                }

                _context.Students.Update(student);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                if (student.RoomId.HasValue)
                {
                    var room = await _context.Rooms.FindAsync(student.RoomId.Value);
                    if (room != null)
                    {
                        room.CurrentOccupancy = Math.Max(0, room.CurrentOccupancy - 1);
                        room.Status = "Available";
                    }
                }
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
    }
}
