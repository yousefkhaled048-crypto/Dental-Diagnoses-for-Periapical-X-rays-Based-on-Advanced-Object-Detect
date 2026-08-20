using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraft;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraftDetails
{
    public class GetMedicalRecordDraftDetailsQuery
      : IRequest<Result<MedicalRecordDraftResponse>>
    {
        public int DraftId { get; set; }

        public GetMedicalRecordDraftDetailsQuery(int draftId)
        {
            DraftId = draftId;
        }
    }
}
