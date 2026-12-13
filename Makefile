PROJECT := $(CURDIR)/SuperBella
APP := $(PROJECT)/Builds/Super Bella.app
UNITY ?= unity

.DEFAULT_GOAL := help
.PHONY: help build run

help:
	@printf '%s\n' \
		'make help   Show this list (default)' \
		'make build  Check the course, build the Mac app, and sign it locally' \
		'make run    Build and launch the game'

build:
	@mkdir -p "$(PROJECT)/Logs"
	"$(UNITY)" run "$(PROJECT)" --log-file "$(PROJECT)/Logs/build-mac.log" --no-tail -- -executeMethod SuperBella.PilotBuild.Mac
	codesign --force --deep --sign - "$(APP)"
	codesign --verify --deep --strict "$(APP)"

run: build
	open -n "$(APP)"
