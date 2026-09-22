using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McQueenMotors.Application.Interfaces;

public interface ITokenService
{
    string CreateToken(
        string userId,
        string name,
        string email,
        string role);
}