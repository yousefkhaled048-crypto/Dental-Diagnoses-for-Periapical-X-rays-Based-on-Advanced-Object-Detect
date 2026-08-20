using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FavoriteDoctors.Commands.AddDoctorToFavorites
{
    public record AddDoctorToFavoritesCommand(
     int DoctorId
 ) : IRequest<Result<string>>;
}
