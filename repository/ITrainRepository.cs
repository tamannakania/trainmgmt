using trainmgmt.Models;

namespace trainmgmt.repository
{
    public interface ITrainRepository
    {
        IEnumerable<TrainDatum> GetAllTrains();

        TrainDatum? GetTrainById(int id);

        void AddTrain(TrainDatum train);

        void UpdateTrain(TrainDatum train);

        void DeleteTrain(int id);
    }
}