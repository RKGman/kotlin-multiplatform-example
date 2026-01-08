import SwiftUI

/**
 * TelemetryDemoView
 *
 * Demonstrates offline-first telemetry with queue and flush.
 * Matches Android TelemetryDemoScreen functionality.
 *
 * **Features:**
 * - Real-time queue size monitoring
 * - Network status indicator
 * - Manual event tracking
 * - Manual flush capability
 * - Event log display
 */
struct TelemetryDemoView: View {
    @StateObject private var viewModel = TelemetryDemoViewModel()

    var body: some View {
        NavigationView {
            List {
                // Status Section
                Section(header: Text("Status")) {
                    HStack {
                        Text("Queue Size")
                        Spacer()
                        Text("\(viewModel.queueSize)")
                            .fontWeight(.bold)
                            .foregroundColor(queueSizeColor)
                    }

                    HStack {
                        Text("Connectivity")
                        Spacer()
                        HStack(spacing: 4) {
                            Circle()
                                .fill(viewModel.isOnline ? Color.green : Color.red)
                                .frame(width: 8, height: 8)
                            Text(viewModel.isOnline ? "Online" : "Offline")
                                .fontWeight(.bold)
                                .foregroundColor(viewModel.isOnline ? .green : .red)
                        }
                    }

                    Text("Auto-flush occurs when queue ≥ 10 events and device is online")
                        .font(.caption)
                        .foregroundColor(.secondary)
                }

                // Actions Section
                Section(header: Text("Actions")) {
                    Button(action: {
                        viewModel.trackTestEvent()
                    }) {
                        Label("Track Test Event", systemImage: "plus.circle")
                    }

                    Button(action: {
                        Task {
                            await viewModel.manualFlush()
                        }
                    }) {
                        if viewModel.isFlushInProgress {
                            HStack {
                                ProgressView()
                                    .scaleEffect(0.8)
                                Text("Flushing...")
                            }
                        } else {
                            Label("Manual Flush", systemImage: "arrow.clockwise")
                        }
                    }
                    .disabled(viewModel.isFlushInProgress)

                    Button(role: .destructive, action: {
                        Task {
                            await viewModel.clearEvents()
                        }
                    }) {
                        Label("Clear All Events", systemImage: "trash")
                    }
                }

                // Status Message
                if let status = viewModel.lastFlushStatus {
                    Section {
                        Text(status)
                            .foregroundColor(status.contains("success") ? .green : .orange)
                            .font(.caption)
                    }
                }

                // Event Log Section
                Section(header: HStack {
                    Text("Event Log")
                    Spacer()
                    Text("\(viewModel.eventLog.count) events")
                        .font(.caption)
                        .foregroundColor(.secondary)
                }) {
                    if viewModel.eventLog.isEmpty {
                        Text("No events tracked yet. Tap 'Track Test Event' to begin.")
                            .foregroundColor(.secondary)
                            .font(.caption)
                    } else {
                        ForEach(viewModel.eventLog) { event in
                            EventLogRow(event: event)
                        }
                    }
                }
            }
            .navigationTitle("Telemetry Demo")
            .toolbar {
                ToolbarItem(placement: .primaryAction) {
                    Button(action: {
                        viewModel.refreshQueueSize()
                    }) {
                        Image(systemName: "arrow.clockwise")
                    }
                }
            }
        }
    }

    private var queueSizeColor: Color {
        switch viewModel.queueSize {
        case 10...:
            return .blue
        case 5..<10:
            return .orange
        default:
            return .primary
        }
    }
}

struct EventLogRow: View {
    let event: EventLogEntry

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            HStack {
                Text(event.eventName)
                    .font(.subheadline)
                    .fontWeight(.medium)
                Spacer()
                Text(event.timestamp, style: .time)
                    .font(.caption)
                    .foregroundColor(.secondary)
            }

            Text("Type: \(event.eventType)")
                .font(.caption)
                .foregroundColor(.secondary)

            if !event.properties.isEmpty {
                Text("Properties: \(formattedProperties)")
                    .font(.caption)
                    .foregroundColor(.secondary)
            }
        }
        .padding(.vertical, 2)
    }

    private var formattedProperties: String {
        event.properties.map { "\($0.key)=\($0.value)" }.joined(separator: ", ")
    }
}

struct EventLogEntry: Identifiable {
    let id = UUID()
    let timestamp: Date
    let eventType: String
    let eventName: String
    let properties: [String: String]
}

#Preview {
    TelemetryDemoView()
}
