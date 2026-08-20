using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FavoriteDoctors.Commands.RemoveDoctorFromFavorites
{
    public record RemoveDoctorFromFavoritesCommand(int DoctorId)
       : IRequest<Result<string>>;
}
