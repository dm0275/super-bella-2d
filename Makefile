PROJECT := $(CURDIR)/SuperBella
APP := $(PROJECT)/Builds/Super Bella.app
UNITY ?= unity

.DEFAULT_GOAL := help
.PHONY: help check build run

help:
	@printf '%s\n' \
		'make help   Show this list (default)' \
		'make check  Verify Sunbell Falls and run Play Mode tests for all levels' \
		'make build  Check Sunbell Falls, build the Mac app, and sign it locally' \
		'make run    Build and launch the game'

check:
	@mkdir -p "$(PROJECT)/Logs"
	"$(UNITY)" run "$(PROJECT)" --log-file "$(PROJECT)/Logs/benchmark.log" --no-tail -- -nographics -executeMethod SuperBella.CourseChecks.Verify
	"$(UNITY)" test "$(PROJECT)" --mode PlayMode --output "$(PROJECT)/Logs/playmode.xml" -- -logFile "$(PROJECT)/Logs/playmode.log"
	@awk '/^Pilot passed in | Xbox route [0-9]/' "$(PROJECT)/Logs/benchmark.log" "$(PROJECT)/Logs/playmode.log"
	@echo "Automated checks passed. See docs/level-standard.md for the playtest checklist."

build:
	@mkdir -p "$(PROJECT)/Logs"
	"$(UNITY)" run "$(PROJECT)" --log-file "$(PROJECT)/Logs/build-mac.log" --no-tail -- -executeMethod SuperBella.PilotBuild.Mac
	codesign --force --deep --sign - "$(APP)"
	codesign --verify --deep --strict "$(APP)"

run: build
	open -n "$(APP)"
