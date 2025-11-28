using System.Threading.Tasks;
using Dumitriu_Constantin_EB_lab5.Models;
namespace Dumitriu_Constantin_EB_lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
