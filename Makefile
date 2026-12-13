PROJECT := $(CURDIR)/SuperBella
APP := $(PROJECT)/Builds/Super Bella.app
UNITY ?= unity

.PHONY: build run

build:
	@mkdir -p "$(PROJECT)/Logs"
	"$(UNITY)" run "$(PROJECT)" --log-file "$(PROJECT)/Logs/build-mac.log" --no-tail -- -executeMethod SuperBella.PilotBuild.Mac
	codesign --force --deep --sign - "$(APP)"
	codesign --verify --deep --strict "$(APP)"

run: build
	open -n "$(APP)"
