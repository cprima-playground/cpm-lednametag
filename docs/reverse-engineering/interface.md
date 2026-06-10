# Interface

## Physical Interface

- **Connection**: USB Type-A (male connector on device)
- **USB Version**: 1.1

## Voltage Levels

- **Bus Powered**: Yes (not self-powered)
- **Max Power Draw**: 70 mA
- **Remote Wakeup**: No

## Enumeration Info

### Device Descriptor

| Field | Value | Notes |
|-------|-------|-------|
| Vendor ID | `0416` | Winbond Electronics Corp. |
| Product ID | `5020` | CH546 |
| Device Class | `0x00` | Defined at Interface level |
| Device Subclass | `0x00` | |
| Device Protocol | `0x00` | |
| Max Packet Size | 64 bytes | |
| USB Version | 1.1.0 | |
| Device Version | 1.0.0 | |
| Manufacturer | (not readable) | |
| Product | (not readable) | |
| Serial | None | |
| Configurations | 1 | |

### Configuration 1

| Field | Value |
|-------|-------|
| Max Power | 70 mA |
| Self Powered | No |
| Remote Wakeup | No |

### Interface 0

| Field | Value | Notes |
|-------|-------|-------|
| Class | `0x03` | HID (Human Interface Device) |
| Subclass | `0x00` | No subclass |
| Protocol | `0x00` | None |
| Endpoints | 2 | |

### Endpoints

| Address | Direction | Type | Max Packet Size | Interval |
|---------|-----------|------|-----------------|----------|
| `0x82` | IN | Interrupt | 64 bytes | 1 ms |
| `0x02` | OUT | Interrupt | 64 bytes | 1 ms |

## Linux Device Nodes

When attached via usbipd:

```
Bus 001 Device 003: ID 0416:5020 Winbond Electronics Corp. CH546
```

Likely appears as `/dev/hidraw*` due to HID class.
