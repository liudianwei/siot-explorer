using System;
using ProtocalManagement;

namespace SCMSExplorer.Pages.Puppages;

public static class DeviceFactoryHelper
{
	public static INewDevice CreateDeviceFactory(NewPlcDeviceViewModel vm, Guid siotId, Guid? plcId)
	{
		INewDevice newDevice = null;
		newDevice = ((ProtocalManagementHelper.Instance.GetProtocalType(vm.DeviceParamContext.ProtocalName) == "COM") ? new NewDevice_SerialBase() : (vm.DeviceParamContext.ProtocalName switch
		{
			"CAN_BUS" => (INewDevice)new NewDevice_CANBUS(), 
			"Focas2" => new NewDevice_Focas2(), 
			"Syntec_RemoteAPI" => new NewDevice_Syntec(), 
			_ => new NewDeviceBase(), 
		}));
		newDevice.SiotId = siotId;
		newDevice.PlcId = plcId;
		newDevice.VmNewDevice = vm.VmNewDevice;
		newDevice.VmNewParams = vm.DeviceParamContext;
		return newDevice;
	}

	public static bool IsShowNewDeviceArrayMenu(string protocalName)
	{
		bool result = true;
		if (ProtocalManagementHelper.Instance.GetProtocalType(protocalName) == "COM")
		{
			result = false;
		}
		else if (protocalName == "Focas2" || protocalName == "Syntec_RemoteAPI")
		{
			result = false;
		}
		return result;
	}

	public static bool IsShowScanParam(string protocalName)
	{
		ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(protocalName);
		if (protocalModelByKey != null && protocalModelByKey.protocalScanParam)
		{
			return true;
		}
		return false;
	}

	public static bool IsAutoDataProtocal(string protocalName)
	{
		bool result = false;
		if (protocalName == "Focas2" || protocalName == "Syntec_RemoteAPI")
		{
			result = true;
		}
		return result;
	}
}
