namespace RolesApp
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Roles
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RoleID { get; set; }

        public string Name { get; set; }

        [StringLength(50)]
        public string Gruppa { get; set; }

        [StringLength(50)]
        public string Vozrast { get; set; }
    }
}
