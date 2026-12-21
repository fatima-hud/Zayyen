using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Dto.Driver;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Drivers
 {
    public interface IDriverService
     {
        Task <Result <List <ResponseDriverDto >>> GetDriversAsync();
        Task <Result <bool >> ConvertUserToDriverAsync(string email);
        Task <Result <bool >> ConvertDriverToUserAsync(string email);
    }
}
