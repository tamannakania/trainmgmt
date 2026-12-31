using trainmgmt.Models;
using Microsoft.EntityFrameworkCore;

namespace trainmgmt.repository
{
    public class TrainRepository : ITrainRepository
    {
        private readonly TrainManagementContext _context;

        public TrainRepository(TrainManagementContext context)
        {
            _context = context;
        }

        // READ: Display all trains
        public IEnumerable<TrainDatum> GetAllTrains()
        {
            return _context.TrainData.ToList();
        }

        // READ: Get train by ID
        public TrainDatum? GetTrainById(int id)
        {
            return _context.TrainData
                .FirstOrDefault(t => t.TrainNum == id);
        }

        // CREATE: Add train
        public void AddTrain(TrainDatum train)
        {
            _context.TrainData.Add(train);
            _context.SaveChanges();
        }

        // UPDATE: Update train
        public void UpdateTrain(TrainDatum train)
        {
            _context.TrainData.Update(train);
            _context.SaveChanges();
        }

        // DELETE: Delete train
        public void DeleteTrain(int id)
        {
            var train = GetTrainById(id);

            if (train != null)
            {
                _context.TrainData.Remove(train);
                _context.SaveChanges();
            }
        }
    }
}