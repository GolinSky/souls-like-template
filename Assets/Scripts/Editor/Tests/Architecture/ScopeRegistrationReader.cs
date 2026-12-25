using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using VContainer;
using VContainer.Unity;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Reads the VContainer registrations a scope makes from its compiled IL, in call order, without building a
    // container. Registrations inside lambdas are not read.
    internal static class ScopeRegistrationReader
    {
        public static List<ScopeRegistration> Read(TypeDefinition scope)
        {
            List<ScopeRegistration> registrations = new();
            foreach (Instruction instruction in scope.Methods.Where(method => method.HasBody).SelectMany(method => method.Body.Instructions))
            {
                if (instruction.Operand is not MethodReference method)
                    continue;

                if (method.Name.StartsWith("Register", StringComparison.Ordinal) && UsesBuilder(method))
                {
                    string typeName = method is GenericInstanceMethod generic
                        ? generic.GenericArguments[generic.GenericArguments.Count - 1].FullName
                        : null;
                    registrations.Add(new ScopeRegistration(method.Name, typeName, ReadLifetime(method, instruction)));
                }
                else if (method.DeclaringType.Name == nameof(RegistrationBuilder) || method.DeclaringType.Name == nameof(ComponentRegistrationBuilder))
                {
                    string arguments = method is GenericInstanceMethod generic
                        ? $"<{string.Join(",", generic.GenericArguments.Select(argument => argument.Name))}>"
                        : string.Empty;
                    registrations[registrations.Count - 1].Contracts.Add(method.Name + arguments);
                }
            }

            return registrations;
        }

        private static bool UsesBuilder(MethodReference method)
        {
            return method.DeclaringType.Name == nameof(IContainerBuilder)
                   || method.Parameters.Any(parameter => parameter.ParameterType.Name == nameof(IContainerBuilder));
        }

        private static string ReadLifetime(MethodReference method, Instruction call)
        {
            if (method.Parameters.Count == 0 || method.Parameters[method.Parameters.Count - 1].ParameterType.Name != nameof(Lifetime))
                return null;
            return ((Lifetime)(call.Previous.OpCode.Code - Code.Ldc_I4_0)).ToString();
        }
    }
}
