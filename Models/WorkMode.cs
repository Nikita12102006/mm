using System;
using System.Collections.Generic;

namespace Trening.Models;

public partial class WorkMode
{
    public int WorkModeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
