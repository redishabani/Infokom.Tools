# Infokom.Tools

A Blazor WebAssembly toolkit of configurable generators and strongly typed converters.

## Generators

- QR codes with correction level, PNG/SVG format, module scale, foreground/background colors, and quiet-zone options (`/generators/qr`)
- UUID versions 1, 3, 4, 5, and 7, with selectable namespaces for name-based UUIDs (`/generators/guid`)
- Cryptographically random passwords with configurable length and character sets (`/generators/password`)
- Random MAC addresses with configurable format, unicast/multicast type, and local/global administration (`/generators/mac`)

## Converters

- Arbitrary-precision integers between binary, octal, decimal, and hexadecimal (`/converters/intbase`)
- Typed hexadecimal colors to RGB and HSL with a preview (`/converters/color`)
- Temperatures between Celsius, Fahrenheit, and Kelvin, including absolute-zero validation (`/converters/temperature`)
- ISO 8601 instants or Unix seconds to UTC, local-time, and Unix representations (`/converters/time`)
- Length, area, volume, speed, and mass using named domain unit definitions, symbols, descriptions, and explicit conversion factors (`/converters/length`, `/converters/area`, `/converters/volume`, `/converters/speed`, `/converters/mass`)

Each tool has its own Application contract and typed request/result models. Unit and numeric inputs use a period as the decimal separator.
