using DataAccesLayer.Repositories;
using EntitiesLayer.Analysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class AnalysisService
    {
        public ProfitReport GenerateReport(ProfitCriteria profitCriteria)
        {
            using (var repo = new AnalysisRepository())
            {
                var data = repo.GetProfitData(profitCriteria);

                var report = new ProfitReport
                {
                    Criteria = profitCriteria,
                    Items = data
                };
                return report;
            }
        }
    }
}
