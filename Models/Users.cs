using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TSVNET.Models
{
    [Table("tb_user")]
    [Index(nameof(CompanyCode), nameof(Id), IsUnique = true)]
    public class User
    {
        [Column("company_code", TypeName = "varchar(20)")]
        [Required]
        [Comment("회사코드")]
        public string CompanyCode { get; set; } = null!;

        [Key]
        [Column("id", TypeName = "varchar(50)")]
        [Required]
        [Comment("아이디")]
        public string Id { get; set; } = null!;

        [Column("user_name", TypeName = "varchar(50)")]
        [Required]
        [Comment("사용자명")]
        public string UserName { get; set; } = null!;

        [Column("password", TypeName = "varchar(64)")]
        [Comment("비밀번호 : SHA256은 64자(16진수)")]
        public string? Password { get; set; }

        [Column("email", TypeName = "varchar(100)")]
        [Comment("이메일")]
        public string? Email { get; set; }

        [Column("authority", TypeName = "varchar(50)")]
        [Comment("권한")]
        public string? Authority { get; set; }

        [Column("position_level", TypeName = "varchar(50)")]
        [Comment("직급 : 사원, 대리, 과장 등")]
        public string? PositionLevel { get; set; }

        [Column("job_title", TypeName = "varchar(50)")]
        [Comment("직책 : 팀장, 본부장 등")]
        public string? JobTitle { get; set; }

        [Column("use_yn", TypeName = "char(1)")]
        [Required]
        [Comment("사용여부")]
        public string UseYn { get; set; } = "Y";

        [Column("created_at")]
        [Comment("생성일시")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        [Comment("수정일시")]
        public DateTime? UpdatedAt { get; set; }

        [Column("created_user", TypeName = "varchar(50)")]
        public string? CreatedUser { get; set; }

        [Column("updated_user", TypeName = "varchar(50)")]
        public string? UpdatedUser { get; set; }
    }
}
