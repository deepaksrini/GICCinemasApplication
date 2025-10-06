using GICCinemas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GICCinemas.Service.Strategies
{

    public interface IRowProcessingStrategy
    {
        IEnumerable<char> GetProcessingOrder(IEnumerable<char> rows, char? startRow = null);
    }

    public class BacktoFrontRowProcessingStrategy : IRowProcessingStrategy
    {
        public IEnumerable<char> GetProcessingOrder(IEnumerable<char> rows, char? startRow = null)
        {
            var ordered = rows.OrderBy(r => r).ToList();

            if (startRow.HasValue)
            {
                int index = ordered.IndexOf(startRow.Value);
                if (index >= 0 && index < ordered.Count - 1)
                {
                    return ordered.Skip(index + 1).Concat(ordered.Take(index + 1));
                }
            }
            return ordered;
        }
    }
}