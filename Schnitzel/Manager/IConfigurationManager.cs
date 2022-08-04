using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IConfigurationManager
{
    public Task<Configuration?> Load();
    public Task<ManagerResult> Update(Configuration configuration);
}