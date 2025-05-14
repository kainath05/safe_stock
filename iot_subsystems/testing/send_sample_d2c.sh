#!/bin/bash

# Replace with your actual IoT Hub name and device ID
IOTHUB_NAME="lab6"
DEVICE_ID="lab6-device"

# Send motion reading
az iot device send-d2c-message -n $IOTHUB_NAME -d $DEVICE_ID \
--props 'measurement=MOTION' \
--data '{"timestamp":"2025-05-13T10:00:00Z","value":1.0,"unit":"bool","measurement":"MOTION","device_id":"sensor-motion-01"}'

# Send door reading
az iot device send-d2c-message -n $IOTHUB_NAME -d $DEVICE_ID \
--props 'measurement=DOOR' \
--data '{"timestamp":"2025-05-13T10:01:00Z","value":0.0,"unit":"bool","measurement":"DOOR","device_id":"sensor-door-01"}'

# # Send temperature reading
# az iot device send-d2c-message -n $IOTHUB_NAME -d $DEVICE_ID \
# --props 'measurement=TEMPERATURE' \
# --data '{"timestamp":"2025-05-13T10:02:00Z","value":21.5,"unit":"celsius","measurement":"TEMPERATURE","device_id":"sensor-temp-01"}'

# # Send GPS reading
# az iot device send-d2c-message -n $IOTHUB_NAME -d $DEVICE_ID \
# --props 'measurement=GPS' \
# --data '{"timestamp":"2025-05-13T10:03:00Z","value":"45.5017,-73.5673","unit":"latlong","measurement":"GPS","device_id":"sensor-gps-01"}'

echo "Test messages sent to IoT Hub: $IOTHUB_NAME"
