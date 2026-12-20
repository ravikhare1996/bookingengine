using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Compilation;

namespace MVCGrid.Web;

public abstract class GridRegistration
{
	public abstract void RegisterGrids();

	public static void RegisterAllGrids()
	{
		IEnumerable<Type> enumerable = FilterTypesInAssemblies(IsGridRegistrationType);
		foreach (Type item in enumerable)
		{
			GridRegistration gridRegistration = (GridRegistration)Activator.CreateInstance(item);
			gridRegistration.RegisterGrids();
		}
	}

	private static bool IsGridRegistrationType(Type type)
	{
		return typeof(GridRegistration).IsAssignableFrom(type) && type.GetConstructor(Type.EmptyTypes) != null;
	}

	private static IEnumerable<Type> FilterTypesInAssemblies(Predicate<Type> predicate)
	{
		IEnumerable<Type> enumerable = Type.EmptyTypes;
		ICollection referencedAssemblies = BuildManager.GetReferencedAssemblies();
		foreach (Assembly item in referencedAssemblies)
		{
			Type[] types;
			try
			{
				types = item.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				types = ex.Types;
			}
			enumerable = enumerable.Concat(types);
		}
		return enumerable.Where((Type type) => TypeIsPublicClass(type) && predicate(type));
	}

	private static bool TypeIsPublicClass(Type type)
	{
		return type != null && type.IsPublic && type.IsClass && !type.IsAbstract;
	}
}
