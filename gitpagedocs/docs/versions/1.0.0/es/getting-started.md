# Primeros pasos

**Invoice Generator** es el portal de negociación de la cartera de cobranza. Cubre tres capacidades:

1. **Cálculo de la deuda** a partir de las cuotas abiertas del contrato.
2. **Generación del acuerdo**, con simulación y validación según las reglas de la cartera.
3. **Emisión de boletos** en PDF, uno por cuota del acuerdo.

## Ejecutar con Docker

```bash
cp .env.example .env        # defina DB_PASSWORD y ADMIN_PASSWORD
docker compose up -d --build
```

| Dirección | Qué |
|-----------|-----|
| http://localhost:8081 | Portal |
| http://localhost:5283/health | Salud de la API |

Ingrese con `ADMIN_USERNAME` y `ADMIN_PASSWORD`. La aplicación crea cuatro contratos de demostración (`CT-2026-0001` a `CT-2026-0004`) con cuotas vencidas y por vencer.

## Flujo en el portal

La interfaz del portal está en portugués; los nombres de los botones se citan tal como aparecen en pantalla.

1. **Calcular dívida** en un contrato activo: totales y memoria de cálculo por cuota.
2. **Simular** el acuerdo eligiendo las cuotas y el primer vencimiento.
3. **Formalizar acordo**: el contrato pasa a negociado y se crean los boletos.
4. **Ver boleto** en PDF o copiar la línea digitable.

En **Histórico de acordos** quedan los acuerdos ya formalizados, con la memoria de cálculo y los boletos.

## Perfiles

| Perfil | Puede |
|--------|-------|
| `User` | Ver y negociar los contratos de los que es titular |
| `Admin` | Ver todos los contratos, registrar y cancelar contratos, gestionar usuarios y consultar la auditoría |

Un usuario registrado desde el portal comienza sin contratos; el administrador define el titular de cada contrato.

## Próximas páginas

- **Alcance técnico**: el documento de alcance para el equipo.
- **Reglas de negocio**: fórmulas y validaciones.
- **Arquitectura** y **Referencia de la API**: cómo se construyó la solución.
- **Despliegue y configuración**: variables y cuidados de producción.
