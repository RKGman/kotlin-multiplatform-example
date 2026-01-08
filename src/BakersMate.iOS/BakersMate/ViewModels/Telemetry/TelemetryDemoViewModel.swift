import Foundation

/**
 * TelemetryDemoViewModel
 *
 * Manages telemetry demo state and integrates with Kotlin SDK TelemetryService.
 * Matches Android TelemetryDemoViewModel functionality.
 */
@MainActor
class TelemetryDemoViewModel: ObservableObject {
    @Published var queueSize = 0
    @Published var isOnline = false
    @Published var isFlushInProgress = false
    @Published var lastFlushStatus: String?
    @Published var eventLog: [EventLogEntry] = []

    private var eventCounter = 0

    // Kotlin SDK instance (will be injected once framework is linked)
    // private let telemetryService = BakersMateSDK.shared.telemetry
    // private let connectivityMonitor = ConnectivityMonitor.shared

    init() {
        // TODO: Observe connectivity changes via Kotlin SDK
        // connectivityMonitor.observeConnectivity { [weak self] isOnline in
        //     self?.isOnline = isOnline
        // }

        // Simulated online status
        isOnline = true

        // Initial queue size check
        refreshQueueSize()
    }

    func trackTestEvent() {
        eventCounter += 1
        let eventName = "test_event_\(eventCounter)"
        let properties = [
            "counter": "\(eventCounter)",
            "timestamp": "\(Date().timeIntervalSince1970)"
        ]

        // Add to local log
        let logEntry = EventLogEntry(
            timestamp: Date(),
            eventType: "user_action",
            eventName: eventName,
            properties: properties
        )
        eventLog.insert(logEntry, at: 0)
        if eventLog.count > 50 {
            eventLog.removeLast()
        }

        // TODO: Track in telemetry service via Kotlin SDK
        // telemetryService.trackEvent(
        //     eventType: "user_action",
        //     eventName: eventName,
        //     properties: properties
        // )

        // Simulated queue size update
        queueSize += 1

        // Refresh after short delay
        Task {
            try? await Task.sleep(nanoseconds: 100_000_000)
            refreshQueueSize()
        }
    }

    func manualFlush() async {
        isFlushInProgress = true
        lastFlushStatus = nil

        // TODO: Flush via Kotlin SDK
        // let success = await telemetryService.flush()

        // Simulated flush
        try? await Task.sleep(nanoseconds: 1_000_000_000)

        let success = true
        queueSize = 0

        isFlushInProgress = false
        lastFlushStatus = success ? "Flush successful" : "Flush failed"

        refreshQueueSize()

        // Clear status after delay
        Task {
            try? await Task.sleep(nanoseconds: 3_000_000_000)
            lastFlushStatus = nil
        }
    }

    func clearEvents() async {
        // TODO: Clear via Kotlin SDK
        // await telemetryService.clearEvents()

        eventLog.removeAll()
        eventCounter = 0
        queueSize = 0
        lastFlushStatus = "Events cleared"

        refreshQueueSize()

        // Clear status after delay
        Task {
            try? await Task.sleep(nanoseconds: 3_000_000_000)
            lastFlushStatus = nil
        }
    }

    func refreshQueueSize() {
        // TODO: Get queue size from Kotlin SDK
        // queueSize = await telemetryService.getQueueSize()

        // For now, simulated
        print("[TelemetryDemo] Queue size: \(queueSize)")
    }
}
