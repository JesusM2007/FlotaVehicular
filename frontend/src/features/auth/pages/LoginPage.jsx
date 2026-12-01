import { Link, useLocation, useNavigate } from "react-router"
import { Controller, useForm } from "react-hook-form"
import { zodResolver } from "@hookform/resolvers/zod"
import { Loader2 } from "lucide-react"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card"
import { Field, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { loginSchema } from "@/schemas/authSchemas"
import { inicioPorRol } from "@/routes/inicioPorRol"
import { useAuth } from "@/context/authSession"
import { applyServerErrors, getErrorMessage } from "@/utils/apiError"

export default function LoginPage() {
  const navigate = useNavigate()
  const { state } = useLocation()
  const { login, sesionFinalizada } = useAuth()

  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm({
    resolver: zodResolver(loginSchema),
    defaultValues: { login: "", password: "" },
  })

  async function onSubmit(values) {
    try {
      const perfil = await login(values.login, values.password)
      toast.success("Sesión iniciada correctamente.")
      const destino = state?.desde
      navigate(destino ? destino.pathname + destino.search + destino.hash : inicioPorRol(perfil.rol), { replace: true })
    } catch (error) {
      const assigned = applyServerErrors(error, setError, ["login", "password"])
      if (!assigned) {
        setError("root", { message: getErrorMessage(error) })
      }
    }
  }

  return (
    <div className="flex min-h-svh items-center justify-center bg-muted/40 p-4">
      <Card className="w-full max-w-sm">
        <CardHeader>
          <CardTitle className="text-xl">Iniciar sesión</CardTitle>
          <CardDescription>Ingrese sus credenciales para continuar.</CardDescription>
        </CardHeader>
        <CardContent>
          {sesionFinalizada && (
            <p role="status" className="mb-4 text-sm text-muted-foreground">
              La sesión venció o dejó de ser válida. Ingrese de nuevo para continuar.
            </p>
          )}
          <form onSubmit={handleSubmit(onSubmit)} noValidate>
            <FieldGroup>
              <Controller
                name="login"
                control={control}
                render={({ field, fieldState }) => (
                  <Field data-invalid={fieldState.invalid}>
                    <FieldLabel htmlFor="login">Usuario</FieldLabel>
                    <Input
                      {...field}
                      id="login"
                      type="text"
                      placeholder="admin"
                      autoComplete="username"
                      aria-invalid={fieldState.invalid}
                    />
                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                  </Field>
                )}
              />

              <Controller
                name="password"
                control={control}
                render={({ field, fieldState }) => (
                  <Field data-invalid={fieldState.invalid}>
                    <FieldLabel htmlFor="password">Contraseña</FieldLabel>
                    <Input
                      {...field}
                      id="password"
                      type="password"
                      autoComplete="current-password"
                      aria-invalid={fieldState.invalid}
                    />
                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                  </Field>
                )}
              />

              {errors.root && (
                <p className="rounded-md bg-destructive/10 px-3 py-2 text-sm text-destructive">
                  {errors.root.message}
                </p>
              )}

              <Button type="submit" className="w-full" disabled={isSubmitting}>
                {isSubmitting && <Loader2 className="animate-spin" />}
                {isSubmitting ? "Ingresando..." : "Ingresar"}
              </Button>
            </FieldGroup>
          </form>
        </CardContent>
        <CardFooter>
          <Button asChild variant="link" className="px-0">
            <Link to="/">Volver al inicio</Link>
          </Button>
        </CardFooter>
      </Card>
    </div>
  )
}
