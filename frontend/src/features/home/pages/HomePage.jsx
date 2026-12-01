import { Link, Navigate } from "react-router"
import { ArrowRight, Car, ClipboardList, Gauge, ShieldCheck, Wrench } from "lucide-react"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { useAuth } from "@/hooks/useAuth"
import Cargando from "@/components/shared/Cargando"
import { inicioPorRol } from "@/routes/inicioPorRol"

const features = [
  {
    title: "Control de vehículos",
    description: "Consulta la identificación, ubicación, estado y características de cada unidad.",
    icon: Car,
  },
  {
    title: "Mantenimiento preventivo",
    description: "Revisa kilometrajes e intervalos para facilitar la planificación del mantenimiento.",
    icon: Wrench,
  },
  {
    title: "Historial operativo",
    description: "Relaciona cada vehículo con sus órdenes y datos relevantes de operación.",
    icon: ClipboardList,
  },
]

export default function HomePage() {
  const { usuario, cargando } = useAuth()
  if (cargando) return <Cargando>Verificando sesión…</Cargando>
  if (usuario) return <Navigate to={inicioPorRol(usuario.rol)} replace />

  return (
    <div className="grid gap-8">
      <section className="relative overflow-hidden rounded-2xl bg-primary px-6 py-10 text-primary-foreground shadow-sm md:px-10 md:py-14">
        <div className="absolute -right-20 -top-24 size-72 rounded-full bg-primary-foreground/5" />
        <div className="absolute -bottom-24 right-24 size-56 rounded-full bg-accent/10" />

        <div className="relative max-w-3xl">
          <Badge className="mb-5 bg-primary-foreground/15 text-primary-foreground hover:bg-primary-foreground/20">
            <Gauge />
            Gestión operativa
          </Badge>
          <h1 className="text-3xl font-bold tracking-tight md:text-5xl">
            Gestión de flota vehicular
          </h1>
          <p className="mt-4 max-w-2xl text-base leading-relaxed text-primary-foreground/80 md:text-lg">
            Centraliza la información de los vehículos institucionales y consulta su estado,
            kilometraje y mantenimiento desde un mismo lugar.
          </p>

          <div className="mt-7 flex flex-wrap gap-3">
            <Button asChild variant="secondary" size="lg">
              <Link to="/activos">
                Ver vehículos
                <ArrowRight />
              </Link>
            </Button>
            <Button
              asChild
              variant="outline"
              size="lg"
              className="border-primary-foreground/30 bg-transparent text-primary-foreground hover:bg-primary-foreground/10 hover:text-primary-foreground"
            >
              <Link to="/login">Iniciar sesión</Link>
            </Button>
          </div>
        </div>
      </section>

      <section>
        <div className="mb-5">
          <p className="text-sm font-medium text-primary">Información de la flota</p>
          <h2 className="mt-1 text-2xl font-semibold tracking-tight">
            Una vista clara para tomar mejores decisiones
          </h2>
          <p className="mt-2 max-w-2xl text-muted-foreground">
            El sistema organiza la información principal de cada unidad y la mantiene disponible
            para su seguimiento operativo.
          </p>
        </div>

        <div className="grid gap-4 md:grid-cols-3">
          {features.map(({ title, description, icon: Icon }, index) => (
            <Card key={title} className="border-border/80 shadow-none">
              <CardHeader>
                <div
                  className={
                    index === 1
                      ? "flex size-10 items-center justify-center rounded-lg bg-accent text-accent-foreground"
                      : "flex size-10 items-center justify-center rounded-lg bg-secondary text-secondary-foreground"
                  }
                >
                  <Icon className="size-5" />
                </div>
                <CardTitle className="mt-2 text-lg">{title}</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="text-sm leading-relaxed text-muted-foreground">{description}</p>
              </CardContent>
            </Card>
          ))}
        </div>
      </section>

      <section className="flex flex-col gap-4 rounded-xl border bg-card p-6 sm:flex-row sm:items-center sm:justify-between">
        <div className="flex items-start gap-3">
          <div className="flex size-10 shrink-0 items-center justify-center rounded-full bg-secondary text-secondary-foreground">
            <ShieldCheck className="size-5" />
          </div>
          <div>
            <h2 className="font-semibold">Acceso seguro a la información</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              El sistema utiliza autenticación mediante JWT para consumir los recursos protegidos
              de la API.
            </p>
          </div>
        </div>
        <Button asChild className="shrink-0">
          <Link to="/activos">Explorar la flota</Link>
        </Button>
      </section>
    </div>
  )
}
