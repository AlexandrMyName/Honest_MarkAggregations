using System.Collections.Generic; 
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;


namespace IKAMark.Utils.Aggregations.Abstractions;

/// <summary>
/// Функция устройства
/// </summary>
public interface IGroupCameraAggregationService
{ 
    /// <summary>
    /// Метод обработки данных
    /// </summary>
    /// <param name="datas">входные параметры</param>
    /// <returns></returns>
    Task<bool> DataProccessing(string[] datas);

}