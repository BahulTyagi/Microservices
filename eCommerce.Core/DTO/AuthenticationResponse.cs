using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO
{
    //public record AuthenticationResponse(Guid userId, string? Email, string? Name, string? Token, bool? Succeess);

    public record AuthenticationResponse
    {
        public Guid userId { get; init; }
        public string? Email { get; init; }
        public string? Name { get; init; }
        public string? Token { get; init; }
        public bool? Success { get; init; }
    }

}
